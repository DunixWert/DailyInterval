import React, { useState } from 'react';
import {
  StyleSheet,
  View,
  Text,
  TouchableOpacity,
  ScrollView,
  TextInput,
  StatusBar,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { Ionicons } from '@expo/vector-icons';
import { useIntervalTimer } from '../hooks/useIntervalTimer';

export default function HomeScreen() {
  const {
    state,
    activeBreakType,
    microSecondsLeft,
    longSecondsLeft,
    breakSecondsLeft,
    checklist,
    eyeBreaksCompleted,
    stretchBreaksCompleted,
    startBreak,
    skipBreak,
    togglePause,
    toggleCheckItem,
    addCheckItem,
    removeCheckItem,
  } = useIntervalTimer();

  const [newNoteText, setNewNoteText] = useState('');

  const formatMinutesSeconds = (totalSec: number) => {
    const mins = Math.floor(totalSec / 60);
    const secs = totalSec % 60;
    return `${mins}:${secs < 10 ? '0' : ''}${secs}`;
  };

  const handleAddNote = () => {
    if (newNoteText.trim()) {
      addCheckItem(newNoteText);
      setNewNoteText('');
    }
  };

  const isOnBreak = state === 'on_break';

  return (
    <SafeAreaView style={styles.safeArea}>
      <StatusBar barStyle="light-content" backgroundColor="#0B0C10" />

      {/* Top Floating Pill Banner */}
      <View style={styles.topPillWrapper}>
        <View style={[styles.topPill, isOnBreak && styles.topPillActive]}>
          <View style={styles.pillRing}>
            <Text style={styles.pillRingText}>
              {isOnBreak ? breakSecondsLeft : formatMinutesSeconds(microSecondsLeft)}
            </Text>
          </View>
          <View style={styles.pillContent}>
            <Text style={styles.pillTitle} numberOfLines={1}>
              {isOnBreak
                ? activeBreakType === 'micro'
                  ? 'Rest eyes • 20ft away'
                  : '5-min rest • Step away'
                : state === 'paused'
                ? 'Timer paused'
                : 'Focus active'}
            </Text>
            <Text style={styles.pillSubtitle} numberOfLines={1}>
              {isOnBreak
                ? 'Breathe and relax'
                : `Next stretch in ${Math.ceil(longSecondsLeft / 60)}m`}
            </Text>
          </View>
          {isOnBreak ? (
            <TouchableOpacity
              onPress={skipBreak}
              style={styles.skipButton}
              activeOpacity={0.7}
              hitSlop={{ top: 10, bottom: 10, left: 10, right: 10 }}>
              <Ionicons name="close" size={16} color="#94A3B8" />
            </TouchableOpacity>
          ) : (
            <TouchableOpacity
              onPress={togglePause}
              style={styles.pauseButton}
              activeOpacity={0.7}>
              <Ionicons
                name={state === 'paused' ? 'play' : 'pause'}
                size={14}
                color="#38BDF8"
              />
            </TouchableOpacity>
          )}
        </View>
      </View>

      <ScrollView
        contentContainerStyle={styles.scrollContent}
        showsVerticalScrollIndicator={false}>
        {/* Active Break Card */}
        {isOnBreak && (
          <View style={styles.activeBreakCard}>
            <View style={styles.breakCardHeader}>
              <Text style={styles.breakCardBadge}>
                {activeBreakType === 'micro' ? 'EYE BREAK' : 'STRETCH BREAK'}
              </Text>
              <Text style={styles.breakCountdownNumber}>
                {formatMinutesSeconds(breakSecondsLeft)}
              </Text>
              <Text style={styles.breakCardMessage}>
                {activeBreakType === 'micro'
                  ? 'Look away at an object 20 feet away to relax eye focus.'
                  : 'Stand up, roll your shoulders, and step away from all screens.'}
              </Text>
            </View>

            {/* Checklist Section for Long Breaks */}
            {activeBreakType === 'long' && (
              <View style={styles.checklistSection}>
                <Text style={styles.checklistSectionTitle}>BREAK CHECKLIST</Text>
                {checklist.map(item => (
                  <TouchableOpacity
                    key={item.id}
                    onPress={() => toggleCheckItem(item.id)}
                    style={[
                      styles.checkItemRow,
                      item.completed && styles.checkItemRowCompleted,
                    ]}
                    activeOpacity={0.7}>
                    <View
                      style={[
                        styles.checkCircle,
                        item.completed && styles.checkCircleCompleted,
                      ]}>
                      {item.completed && (
                        <Ionicons name="checkmark" size={14} color="#0B0C10" />
                      )}
                    </View>
                    <Text
                      style={[
                        styles.checkItemText,
                        item.completed && styles.checkItemTextCompleted,
                      ]}>
                      {item.text}
                    </Text>
                  </TouchableOpacity>
                ))}
              </View>
            )}
          </View>
        )}

        {/* Quick Action Trigger Buttons */}
        <View style={styles.section}>
          <Text style={styles.sectionHeader}>QUICK BREAK TRIGGERS</Text>
          <View style={styles.actionRow}>
            <TouchableOpacity
              style={styles.actionCard}
              onPress={() => startBreak('micro')}
              activeOpacity={0.8}>
              <View style={[styles.actionIconBadge, { backgroundColor: '#1E293B' }]}>
                <Ionicons name="eye-outline" size={20} color="#38BDF8" />
              </View>
              <Text style={styles.actionCardTitle}>Eye Break</Text>
              <Text style={styles.actionCardSubtitle}>20 seconds</Text>
            </TouchableOpacity>

            <TouchableOpacity
              style={styles.actionCard}
              onPress={() => startBreak('long')}
              activeOpacity={0.8}>
              <View style={[styles.actionIconBadge, { backgroundColor: '#142E28' }]}>
                <Ionicons name="body-outline" size={20} color="#34D399" />
              </View>
              <Text style={styles.actionCardTitle}>Stretch Break</Text>
              <Text style={styles.actionCardSubtitle}>5 minutes</Text>
            </TouchableOpacity>
          </View>
        </View>

        {/* Stretch & Quick Notes Checklist */}
        <View style={styles.section}>
          <View style={styles.sectionHeaderRow}>
            <Text style={styles.sectionHeader}>STRETCH &amp; BREAK NOTES</Text>
            <Text style={styles.sectionSubBadge}>Tap to check off</Text>
          </View>

          <View style={styles.cardContainer}>
            {checklist.map(item => (
              <View key={item.id} style={styles.checkItemRow}>
                <TouchableOpacity
                  style={{ flexDirection: 'row', alignItems: 'center', flex: 1 }}
                  onPress={() => toggleCheckItem(item.id)}
                  activeOpacity={0.7}>
                  <View
                    style={[
                      styles.checkCircle,
                      item.completed && styles.checkCircleCompleted,
                    ]}>
                    {item.completed && (
                      <Ionicons name="checkmark" size={13} color="#0B0C10" />
                    )}
                  </View>
                  <Text
                    style={[
                      styles.checkItemText,
                      item.completed && styles.checkItemTextCompleted,
                    ]}>
                    {item.text}
                  </Text>
                </TouchableOpacity>

                <TouchableOpacity
                  onPress={() => removeCheckItem(item.id)}
                  style={styles.deleteButton}
                  hitSlop={{ top: 8, bottom: 8, left: 8, right: 8 }}>
                  <Ionicons name="trash-outline" size={14} color="#475569" />
                </TouchableOpacity>
              </View>
            ))}

            {/* Quick Add Note Input */}
            <View style={styles.addNoteRow}>
              <TextInput
                style={styles.addNoteInput}
                placeholder="Add stretch or break note..."
                placeholderTextColor="#64748B"
                value={newNoteText}
                onChangeText={setNewNoteText}
                onSubmitEditing={handleAddNote}
                returnKeyType="done"
              />
              <TouchableOpacity
                style={styles.addNoteButton}
                onPress={handleAddNote}
                activeOpacity={0.7}>
                <Ionicons name="add" size={18} color="#38BDF8" />
              </TouchableOpacity>
            </View>
          </View>
        </View>

        {/* Daily Stats Summary */}
        <View style={styles.section}>
          <Text style={styles.sectionHeader}>TODAY'S REST STATS</Text>
          <View style={styles.statsCard}>
            <View style={styles.statCol}>
              <Text style={styles.statNumber}>{eyeBreaksCompleted}</Text>
              <Text style={styles.statLabel}>Eye Breaks</Text>
            </View>
            <View style={styles.statDivider} />
            <View style={styles.statCol}>
              <Text style={styles.statNumber}>{stretchBreaksCompleted}</Text>
              <Text style={styles.statLabel}>Stretch Breaks</Text>
            </View>
            <View style={styles.statDivider} />
            <View style={styles.statCol}>
              <Text style={[styles.statNumber, { color: '#34D399' }]}>
                {eyeBreaksCompleted * 20 + stretchBreaksCompleted * 300}s
              </Text>
              <Text style={styles.statLabel}>Rested</Text>
            </View>
          </View>
        </View>
      </ScrollView>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  safeArea: {
    flex: 1,
    backgroundColor: '#0B0C10',
  },
  topPillWrapper: {
    paddingHorizontal: 16,
    paddingTop: 8,
    paddingBottom: 10,
    alignItems: 'center',
  },
  topPill: {
    width: '100%',
    maxWidth: 380,
    height: 52,
    backgroundColor: '#12141D',
    borderRadius: 26,
    borderWidth: 1,
    borderColor: '#222636',
    flexDirection: 'row',
    alignItems: 'center',
    paddingHorizontal: 12,
  },
  topPillActive: {
    borderColor: '#38BDF8',
    backgroundColor: '#0F172A',
  },
  pillRing: {
    width: 32,
    height: 32,
    borderRadius: 16,
    borderWidth: 2,
    borderColor: '#38BDF8',
    alignItems: 'center',
    justifyContent: 'center',
    marginRight: 10,
  },
  pillRingText: {
    color: '#38BDF8',
    fontSize: 10,
    fontWeight: 'bold',
  },
  pillContent: {
    flex: 1,
  },
  pillTitle: {
    color: '#F8FAFC',
    fontSize: 13,
    fontWeight: '600',
  },
  pillSubtitle: {
    color: '#94A3B8',
    fontSize: 11,
  },
  skipButton: {
    width: 28,
    height: 28,
    borderRadius: 14,
    backgroundColor: '#1E2332',
    alignItems: 'center',
    justifyContent: 'center',
  },
  pauseButton: {
    width: 28,
    height: 28,
    borderRadius: 14,
    backgroundColor: '#1E2332',
    alignItems: 'center',
    justifyContent: 'center',
  },
  scrollContent: {
    paddingHorizontal: 16,
    paddingBottom: 40,
  },
  activeBreakCard: {
    backgroundColor: '#131622',
    borderRadius: 18,
    padding: 18,
    borderWidth: 1,
    borderColor: '#38BDF8',
    marginBottom: 20,
  },
  breakCardHeader: {
    alignItems: 'center',
  },
  breakCardBadge: {
    color: '#38BDF8',
    fontSize: 11,
    fontWeight: 'bold',
    letterSpacing: 1.2,
    marginBottom: 4,
  },
  breakCountdownNumber: {
    color: '#F8FAFC',
    fontSize: 48,
    fontWeight: '800',
    fontVariant: ['tabular-nums'],
  },
  breakCardMessage: {
    color: '#94A3B8',
    fontSize: 13,
    textAlign: 'center',
    marginTop: 6,
    lineHeight: 18,
  },
  checklistSection: {
    marginTop: 16,
    borderTopWidth: 1,
    borderTopColor: '#202434',
    paddingTop: 12,
  },
  checklistSectionTitle: {
    color: '#64748B',
    fontSize: 11,
    fontWeight: '700',
    letterSpacing: 1,
    marginBottom: 8,
  },
  section: {
    marginBottom: 22,
  },
  sectionHeaderRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 8,
  },
  sectionHeader: {
    color: '#64748B',
    fontSize: 11,
    fontWeight: '700',
    letterSpacing: 1,
  },
  sectionSubBadge: {
    color: '#38BDF8',
    fontSize: 11,
  },
  actionRow: {
    flexDirection: 'row',
    gap: 12,
    marginTop: 8,
  },
  actionCard: {
    flex: 1,
    backgroundColor: '#13151E',
    borderRadius: 16,
    padding: 14,
    borderWidth: 1,
    borderColor: '#222636',
  },
  actionIconBadge: {
    width: 38,
    height: 38,
    borderRadius: 19,
    alignItems: 'center',
    justifyContent: 'center',
    marginBottom: 10,
  },
  actionCardTitle: {
    color: '#F8FAFC',
    fontSize: 14,
    fontWeight: '600',
  },
  actionCardSubtitle: {
    color: '#94A3B8',
    fontSize: 12,
    marginTop: 2,
  },
  cardContainer: {
    backgroundColor: '#13151E',
    borderRadius: 16,
    padding: 12,
    borderWidth: 1,
    borderColor: '#222636',
  },
  checkItemRow: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingVertical: 10,
    borderBottomWidth: 1,
    borderBottomColor: '#1A1D2B',
  },
  checkItemRowCompleted: {
    opacity: 0.65,
  },
  checkCircle: {
    width: 22,
    height: 22,
    borderRadius: 6,
    borderWidth: 1.5,
    borderColor: '#3B4254',
    alignItems: 'center',
    justifyContent: 'center',
    marginRight: 10,
    backgroundColor: '#161924',
  },
  checkCircleCompleted: {
    backgroundColor: '#38BDF8',
    borderColor: '#38BDF8',
  },
  checkItemText: {
    color: '#E2E8F0',
    fontSize: 13,
    flex: 1,
  },
  checkItemTextCompleted: {
    textDecorationLine: 'line-through',
    color: '#64748B',
  },
  deleteButton: {
    padding: 4,
  },
  addNoteRow: {
    flexDirection: 'row',
    alignItems: 'center',
    marginTop: 10,
    backgroundColor: '#191C27',
    borderRadius: 10,
    paddingHorizontal: 10,
  },
  addNoteInput: {
    flex: 1,
    color: '#F8FAFC',
    fontSize: 12.5,
    paddingVertical: 8,
  },
  addNoteButton: {
    padding: 6,
  },
  statsCard: {
    flexDirection: 'row',
    backgroundColor: '#13151E',
    borderRadius: 16,
    borderWidth: 1,
    borderColor: '#222636',
    paddingVertical: 16,
    marginTop: 8,
  },
  statCol: {
    flex: 1,
    alignItems: 'center',
  },
  statDivider: {
    width: 1,
    backgroundColor: '#222636',
  },
  statNumber: {
    color: '#F8FAFC',
    fontSize: 22,
    fontWeight: '800',
  },
  statLabel: {
    color: '#94A3B8',
    fontSize: 11,
    marginTop: 2,
  },
});
