export type BreakType = 'micro' | 'long';

export type IntervalState = 'working' | 'on_break' | 'paused';

export interface ChecklistItem {
  id: string;
  text: string;
  completed: boolean;
}

export interface IntervalSettings {
  microIntervalMinutes: number;
  microBreakSeconds: number;
  longBreakEnabled: boolean;
  longIntervalMinutes: number;
  longBreakMinutes: number;
  hapticsEnabled: boolean;
  soundEnabled: boolean;
}
