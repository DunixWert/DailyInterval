import React, { useState } from 'react';
import {
  StyleSheet,
  View,
  Text,
  Switch,
  ScrollView,
  StatusBar,
} from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { Ionicons } from '@expo/vector-icons';

export default function SettingsScreen() {
  const [haptics, setHaptics] = useState(true);
  const [sound, setSound] = useState(true);
  const [notifications, setNotifications] = useState(true);
  const [hourlyBreak, setHourlyBreak] = useState(true);

  return (
    <SafeAreaView style={styles.safeArea}>
      <StatusBar barStyle="light-content" backgroundColor="#0B0C10" />

      <ScrollView contentContainerStyle={styles.container}>
        <View style={styles.header}>
          <Text style={styles.title}>Preferences</Text>
          <Text style={styles.subtitle}>Configure mobile intervals and alerts</Text>
        </View>

        {/* Timers Section */}
        <View style={styles.section}>
          <Text style={styles.sectionTitle}>INTERVAL CADENCE</Text>
          <View style={styles.card}>
            <View style={styles.row}>
              <View style={styles.rowTextCol}>
                <Text style={styles.rowTitle}>Eye Strain Break</Text>
                <Text style={styles.rowSubtitle}>20 seconds rest every 20 mins</Text>
              </View>
              <Text style={styles.rowValue}>20m / 20s</Text>
            </View>

            <View style={styles.divider} />

            <View style={styles.row}>
              <View style={styles.rowTextCol}>
                <Text style={styles.rowTitle}>Hourly Movement Break</Text>
                <Text style={styles.rowSubtitle}>5 minutes rest every 60 mins</Text>
              </View>
              <Switch
                value={hourlyBreak}
                onValueChange={setHourlyBreak}
                trackColor={{ false: '#1E2332', true: '#38BDF8' }}
                thumbColor="#FFFFFF"
              />
            </View>
          </View>
        </View>

        {/* Feedback Section */}
        <View style={styles.section}>
          <Text style={styles.sectionTitle}>FEEDBACK &amp; NOTIFICATIONS</Text>
          <View style={styles.card}>
            <View style={styles.row}>
              <View style={styles.rowTextCol}>
                <Text style={styles.rowTitle}>Haptic Feedback</Text>
                <Text style={styles.rowSubtitle}>Tactile vibration on checklist taps</Text>
              </View>
              <Switch
                value={haptics}
                onValueChange={setHaptics}
                trackColor={{ false: '#1E2332', true: '#38BDF8' }}
                thumbColor="#FFFFFF"
              />
            </View>

            <View style={styles.divider} />

            <View style={styles.row}>
              <View style={styles.rowTextCol}>
                <Text style={styles.rowTitle}>Soothing Chimes</Text>
                <Text style={styles.rowSubtitle}>Play gentle acoustic bell chimes</Text>
              </View>
              <Switch
                value={sound}
                onValueChange={setSound}
                trackColor={{ false: '#1E2332', true: '#38BDF8' }}
                thumbColor="#FFFFFF"
              />
            </View>

            <View style={styles.divider} />

            <View style={styles.row}>
              <View style={styles.rowTextCol}>
                <Text style={styles.rowTitle}>Lock Screen Notifications</Text>
                <Text style={styles.rowSubtitle}>Reminders when phone is locked</Text>
              </View>
              <Switch
                value={notifications}
                onValueChange={setNotifications}
                trackColor={{ false: '#1E2332', true: '#38BDF8' }}
                thumbColor="#FFFFFF"
              />
            </View>
          </View>
        </View>

        {/* About App */}
        <View style={styles.section}>
          <Text style={styles.sectionTitle}>ABOUT</Text>
          <View style={styles.card}>
            <View style={styles.row}>
              <View style={styles.rowTextCol}>
                <Text style={styles.rowTitle}>DailyInterval</Text>
                <Text style={styles.rowSubtitle}>v1.0.0 • React Native &amp; .NET 8</Text>
              </View>
              <Ionicons name="sparkles" size={18} color="#38BDF8" />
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
  container: {
    padding: 16,
    paddingBottom: 40,
  },
  header: {
    marginBottom: 20,
  },
  title: {
    color: '#F8FAFC',
    fontSize: 22,
    fontWeight: 'bold',
  },
  subtitle: {
    color: '#94A3B8',
    fontSize: 13,
    marginTop: 2,
  },
  section: {
    marginBottom: 20,
  },
  sectionTitle: {
    color: '#64748B',
    fontSize: 11,
    fontWeight: '700',
    letterSpacing: 1,
    marginBottom: 8,
  },
  card: {
    backgroundColor: '#13151E',
    borderRadius: 16,
    padding: 14,
    borderWidth: 1,
    borderColor: '#222636',
  },
  row: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingVertical: 6,
  },
  rowTextCol: {
    flex: 1,
    marginRight: 10,
  },
  rowTitle: {
    color: '#F8FAFC',
    fontSize: 14,
    fontWeight: '600',
  },
  rowSubtitle: {
    color: '#94A3B8',
    fontSize: 12,
    marginTop: 2,
  },
  rowValue: {
    color: '#38BDF8',
    fontSize: 13,
    fontWeight: '600',
  },
  divider: {
    height: 1,
    backgroundColor: '#1C202E',
    marginVertical: 10,
  },
});
