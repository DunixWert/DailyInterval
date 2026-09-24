import { useState, useEffect, useRef, useCallback } from 'react';
import * as Haptics from 'expo-haptics';
import { BreakType, IntervalState, ChecklistItem, IntervalSettings } from '../types/interval';

const DEFAULT_SETTINGS: IntervalSettings = {
  microIntervalMinutes: 20,
  microBreakSeconds: 20,
  longBreakEnabled: true,
  longIntervalMinutes: 60,
  longBreakMinutes: 5,
  hapticsEnabled: true,
  soundEnabled: true,
};

const INITIAL_CHECKLIST: ChecklistItem[] = [
  { id: '1', text: 'Stand up & stretch arms', completed: false },
  { id: '2', text: 'Drink a glass of water', completed: false },
  { id: '3', text: 'Relax shoulders & breathe', completed: false },
];

export function useIntervalTimer() {
  const [settings, setSettings] = useState<IntervalSettings>(DEFAULT_SETTINGS);
  const [state, setState] = useState<IntervalState>('working');
  const [activeBreakType, setActiveBreakType] = useState<BreakType>('micro');

  const [microSecondsLeft, setMicroSecondsLeft] = useState(DEFAULT_SETTINGS.microIntervalMinutes * 60);
  const [longSecondsLeft, setLongSecondsLeft] = useState(DEFAULT_SETTINGS.longIntervalMinutes * 60);
  const [breakSecondsLeft, setBreakSecondsLeft] = useState(DEFAULT_SETTINGS.microBreakSeconds);

  const [checklist, setChecklist] = useState<ChecklistItem[]>(INITIAL_CHECKLIST);
  const [eyeBreaksCompleted, setEyeBreaksCompleted] = useState(0);
  const [stretchBreaksCompleted, setStretchBreaksCompleted] = useState(0);

  const timerRef = useRef<ReturnType<typeof setInterval> | null>(null);

  const triggerHaptic = useCallback(async (type: 'light' | 'success' | 'warning' = 'light') => {
    if (!settings.hapticsEnabled) return;
    try {
      if (type === 'light') {
        await Haptics.impactAsync(Haptics.ImpactFeedbackStyle.Light);
      } else if (type === 'success') {
        await Haptics.notificationAsync(Haptics.NotificationFeedbackType.Success);
      } else if (type === 'warning') {
        await Haptics.notificationAsync(Haptics.NotificationFeedbackType.Warning);
      }
    } catch {
      // Best effort on platforms without haptic engine
    }
  }, [settings.hapticsEnabled]);

  const startBreak = useCallback((type: BreakType) => {
    setActiveBreakType(type);
    const duration = type === 'micro' ? settings.microBreakSeconds : settings.longBreakMinutes * 60;
    setBreakSecondsLeft(duration);
    setState('on_break');
    triggerHaptic('success');
  }, [settings, triggerHaptic]);

  const completeBreak = useCallback(() => {
    setState('working');
    if (activeBreakType === 'micro') {
      setEyeBreaksCompleted(prev => prev + 1);
      setMicroSecondsLeft(settings.microIntervalMinutes * 60);
    } else {
      setStretchBreaksCompleted(prev => prev + 1);
      setLongSecondsLeft(settings.longIntervalMinutes * 60);
      setMicroSecondsLeft(settings.microIntervalMinutes * 60);
      // Reset checklist items for the next break
      setChecklist(prev => prev.map(item => ({ ...item, completed: false })));
    }
    triggerHaptic('success');
  }, [activeBreakType, settings, triggerHaptic]);

  const skipBreak = useCallback(() => {
    setState('working');
    if (activeBreakType === 'micro') {
      setMicroSecondsLeft(settings.microIntervalMinutes * 60);
    } else {
      setLongSecondsLeft(settings.longIntervalMinutes * 60);
    }
    triggerHaptic('light');
  }, [activeBreakType, settings, triggerHaptic]);

  const togglePause = useCallback(() => {
    setState(prev => {
      const next = prev === 'paused' ? 'working' : 'paused';
      triggerHaptic('light');
      return next;
    });
  }, [triggerHaptic]);

  const toggleCheckItem = useCallback((id: string) => {
    setChecklist(prev =>
      prev.map(item => {
        if (item.id === id) {
          const nextVal = !item.completed;
          if (nextVal) {
            triggerHaptic('light');
          }
          return { ...item, completed: nextVal };
        }
        return item;
      })
    );
  }, [triggerHaptic]);

  const addCheckItem = useCallback((text: string) => {
    if (!text.trim()) return;
    setChecklist(prev => [
      ...prev,
      { id: Date.now().toString(), text: text.trim(), completed: false },
    ]);
    triggerHaptic('light');
  }, [triggerHaptic]);

  const removeCheckItem = useCallback((id: string) => {
    setChecklist(prev => prev.filter(item => item.id !== id));
  }, []);

  // Main countdown interval loop
  useEffect(() => {
    if (state === 'paused') {
      if (timerRef.current) clearInterval(timerRef.current);
      return;
    }

    timerRef.current = setInterval(() => {
      if (state === 'working') {
        // Long break check
        if (settings.longBreakEnabled) {
          setLongSecondsLeft(prev => {
            if (prev <= 1) {
              startBreak('long');
              return settings.longIntervalMinutes * 60;
            }
            return prev - 1;
          });
        }

        // Micro break check
        setMicroSecondsLeft(prev => {
          if (prev <= 1) {
            startBreak('micro');
            return settings.microIntervalMinutes * 60;
          }
          return prev - 1;
        });
      } else if (state === 'on_break') {
        setBreakSecondsLeft(prev => {
          if (prev <= 1) {
            completeBreak();
            return 0;
          }
          return prev - 1;
        });
      }
    }, 1000);

    return () => {
      if (timerRef.current) clearInterval(timerRef.current);
    };
  }, [state, settings, startBreak, completeBreak]);

  return {
    state,
    activeBreakType,
    microSecondsLeft,
    longSecondsLeft,
    breakSecondsLeft,
    checklist,
    settings,
    setSettings,
    eyeBreaksCompleted,
    stretchBreaksCompleted,
    startBreak,
    completeBreak,
    skipBreak,
    togglePause,
    toggleCheckItem,
    addCheckItem,
    removeCheckItem,
  };
}
