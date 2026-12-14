import { useEffect, useRef, useState } from 'react';
import { Bot, Send } from 'lucide-react';
import { QUICK_CHAT_PROMPTS } from '../../lib/constants';
import { MAX_CHAT_TEXT } from '../../hooks/useCoach';
import type { ChatMessage } from '../../types/entities/ChatMessage';
import type { FormEvent, ReactNode } from 'react';

const AiAvatar = () => (
  <div className="w-8 h-8 rounded-xl bg-violet-500/25 border border-violet-400/40 text-violet-300 flex items-center justify-center text-[11px] font-black shrink-0">
    AI
  </div>
);

interface AiBubbleProps { children: ReactNode; }

const AiBubble = ({ children }: AiBubbleProps) => (
  <div className="flex items-start gap-2.5">
    <AiAvatar />
    <div className="max-w-[85%] rounded-2xl rounded-tr-sm p-3 bg-obsidian-900/90 border border-white/[0.08] text-xs sm:text-sm text-slate-200 leading-7 whitespace-pre-wrap">
      {children}
    </div>
  </div>
);

interface ChatTabProps {
  name: string;
  messages: ChatMessage[];
  busy: boolean;
  loading: boolean;
  onSend: (message: string) => void | Promise<void>;
}

export default function ChatTab({ name, messages, busy, loading, onSend }: ChatTabProps) {
  const [input, setInput] = useState('');
  const endRef = useRef(null);

  useEffect(() => {
    endRef.current?.scrollIntoView({ block: 'end' });
  }, [messages, busy]);

  const submit = (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!input.trim()) return;
    onSend(input);
    setInput('');
  };

  return (
    <div className="glass-card rounded-2xl sm:rounded-3xl border border-violet-500/25 overflow-hidden flex flex-col h-[540px] sm:h-[580px]">
      <div className="px-4 py-3.5 bg-obsidian-900/90 border-b border-white/[0.08] flex items-center justify-between">
        <div className="flex items-center gap-2.5">
          <div className="w-9 h-9 rounded-xl bg-gradient-to-br from-violet-500 to-cyan-500 flex items-center justify-center text-white">
            <Bot className="w-4 h-4" />
          </div>
          <div>
            <h3 className="text-xs sm:text-sm font-extrabold text-white">گفتگوی مستقیم با مربی هوشمند</h3>
            <p className="text-[10px] text-emerald-400">متصل به داده‌های واقعی وزن و ریکاوری شما</p>
          </div>
        </div>
        <span className="text-[10px] text-slate-500">گفتگوی ذخیره‌شده</span>
      </div>

      <div className="flex-1 overflow-y-auto p-4 space-y-3.5">
        <AiBubble>
          سلام {name}! من مربی هوش مصنوعی فیت‌مینو هستم و به روند وزن، خواب و هدف شما دسترسی دارم. هر سؤالی درباره تمرین یا تغذیه داری بپرس!
        </AiBubble>
        {loading && <div className="text-xs text-slate-400 text-center py-3">در حال بارگذاری گفتگو...</div>}
        {messages.map((m, i) =>
          m.role === 'User' ? (
            <div key={i} className="flex justify-end">
              <div className="max-w-[85%] rounded-2xl rounded-tl-sm p-3 bg-gradient-to-l from-emerald-500/20 to-cyan-500/15 border border-emerald-400/35 text-xs sm:text-sm text-white leading-7 whitespace-pre-wrap">
                {m.text}
              </div>
            </div>
          ) : (
            <AiBubble key={i}>{m.text}</AiBubble>
          )
        )}
        {busy && <div className="text-xs text-violet-300 px-3 py-2">مربی در حال نوشتن پاسخ...</div>}
        <div ref={endRef} />
      </div>

      <div className="px-3 py-2 bg-obsidian-950/60 border-t border-white/[0.06] flex items-center gap-2 overflow-x-auto no-scrollbar">
        {QUICK_CHAT_PROMPTS.map((q) => (
          <button
            key={q}
            type="button"
            onClick={() => onSend(q)}
            className="shrink-0 px-3 py-1.5 rounded-xl text-[11px] font-semibold bg-white/[0.05] hover:bg-violet-500/20 text-slate-300 border border-white/10 transition"
          >
            {q}
          </button>
        ))}
      </div>

      <form onSubmit={submit} className="p-3 bg-obsidian-900/90 border-t border-white/[0.08] flex items-center gap-2">
        <input
          type="text"
          required
          maxLength={MAX_CHAT_TEXT}
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="سؤالت رو از مربی بپرس..."
          className="neon-input flex-1 rounded-2xl px-3.5 py-2.5"
        />
        <button type="submit" disabled={busy} className="btn-ai min-h-[44px] px-4 rounded-2xl text-xs flex items-center gap-1.5 shrink-0">
          <span>ارسال</span>
          <Send className="w-4 h-4 -rotate-90" />
        </button>
      </form>
    </div>
  );
}
