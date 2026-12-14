import { LayoutDashboard, CalendarPlus, Sparkles, UserCog } from 'lucide-react';
import type { LucideIcon } from 'lucide-react';

export type NavItemId = 'dashboard' | 'logs' | 'coach' | 'profile';

export interface NavItem {
  id: NavItemId;
  label: string;
  icon: LucideIcon;
}

export const NAV_ITEMS: NavItem[] = [
  { id: 'dashboard', label: 'داشبورد', icon: LayoutDashboard },
  { id: 'logs', label: 'ثبت روزانه', icon: CalendarPlus },
  { id: 'coach', label: 'مربی هوشمند', icon: Sparkles },
  { id: 'profile', label: 'پروفایل', icon: UserCog },
];
