using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WonderZones
{
    // Erkennt das Verschieben von Fenstern und rastet sie in Zonen ein.
    public class ZoneEngine : IDisposable
    {
        private readonly Settings settings;
        private readonly Overlay overlay = new Overlay();
        private readonly Timer timer = new Timer { Interval = 30 };
        private readonly NativeMethods.WinEventDelegate callback;
        private IntPtr hookStart, hookEnd;

        private bool dragging;
        private bool cancelled; // Ziehen mit Esc abgebrochen
        private IntPtr dragWindow;
        private Screen currentScreen;
        private List<Rectangle> currentZones = new List<Rectangle>();
        private int currentIndex = -1;

        public bool Enabled = true;

        public ZoneEngine(Settings s)
        {
            settings = s;
            callback = OnWinEvent;
            hookStart = NativeMethods.SetWinEventHook(NativeMethods.EVENT_SYSTEM_MOVESIZESTART, NativeMethods.EVENT_SYSTEM_MOVESIZESTART,
                IntPtr.Zero, callback, 0, 0, NativeMethods.WINEVENT_OUTOFCONTEXT);
            hookEnd = NativeMethods.SetWinEventHook(NativeMethods.EVENT_SYSTEM_MOVESIZEEND, NativeMethods.EVENT_SYSTEM_MOVESIZEEND,
                IntPtr.Zero, callback, 0, 0, NativeMethods.WINEVENT_OUTOFCONTEXT);
            timer.Tick += delegate { Tick(); };
            overlay.CreateControl();
            IntPtr unused = overlay.Handle; // Handle früh erzeugen
        }

        private void OnWinEvent(IntPtr hook, uint evt, IntPtr hwnd, int idObject, int idChild, uint thread, uint time)
        {
            if (idObject != 0) return; // nur das Fenster selbst
            if (evt == NativeMethods.EVENT_SYSTEM_MOVESIZESTART) BeginDrag(hwnd);
            else if (evt == NativeMethods.EVENT_SYSTEM_MOVESIZEEND) EndDrag(hwnd);
        }

        private void BeginDrag(IntPtr hwnd)
        {
            if (!Enabled) return;
            // Nur Verschieben (Klick auf Titelleiste), nicht Größe ändern.
            POINT p;
            NativeMethods.GetCursorPos(out p);
            IntPtr lParam = (IntPtr)((p.Y << 16) | (p.X & 0xFFFF));
            int hit = (int)(long)NativeMethods.SendMessage(hwnd, NativeMethods.WM_NCHITTEST, IntPtr.Zero, lParam) & 0xFFFF;
            // Größenänderung (Ränder/Ecken, HTLEFT..HTBOTTOMRIGHT = 10..17) ignorieren.
            // Alles andere gilt als Verschieben (Explorer in Win11 meldet in der Titelleiste HTCLIENT).
            if (hit >= 10 && hit <= 17) return;

            dragging = true;
            dragWindow = hwnd;
            cancelled = false;
            currentScreen = null;
            currentIndex = -1;
            timer.Start();
        }

        private static bool ShiftDown()
        {
            return (NativeMethods.GetAsyncKeyState(NativeMethods.VK_SHIFT) & 0x8000) != 0;
        }

        private static bool EscapeDown()
        {
            return (NativeMethods.GetAsyncKeyState(NativeMethods.VK_ESCAPE) & 0x8000) != 0;
        }

        // Prüft, ob das Fenster noch verschoben wird (fängt verlorene MOVESIZEEND-Ereignisse ab,
        // z. B. wenn das Fenster während des Ziehens geschlossen wurde).
        private static bool StillMoving(IntPtr hwnd)
        {
            uint tid = NativeMethods.GetWindowThreadProcessId(hwnd, IntPtr.Zero);
            if (tid == 0) return false;
            GUITHREADINFO info = new GUITHREADINFO();
            info.cbSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(GUITHREADINFO));
            if (!NativeMethods.GetGUIThreadInfo(tid, ref info)) return true; // im Zweifel weitermachen
            return (info.flags & NativeMethods.GUI_INMOVESIZE) != 0;
        }

        private void Tick()
        {
            if (!dragging) return;

            if (!StillMoving(dragWindow)) { CancelDrag(); return; }
            if (EscapeDown()) cancelled = true;

            if (cancelled || ShiftDown())
            {
                currentIndex = -1;
                if (overlay.Visible) overlay.Hide();
                return;
            }

            POINT p;
            NativeMethods.GetCursorPos(out p);
            Point pt = new Point(p.X, p.Y);
            Screen screen = Screen.FromPoint(pt);

            if (currentScreen == null || currentScreen.DeviceName != screen.DeviceName || !overlay.Visible)
            {
                currentScreen = screen;
                currentZones = settings.GetZoneRects(screen.WorkingArea);
                overlay.Configure(screen.WorkingArea, currentZones, settings.ZoneColor, settings.Opacity);
                if (!overlay.Visible) overlay.Show();
            }

            int idx = -1;
            for (int i = 0; i < currentZones.Count; i++)
                if (currentZones[i].Contains(pt)) { idx = i; break; }
            currentIndex = idx;
            overlay.SetHighlight(idx);
        }

        private void EndDrag(IntPtr hwnd)
        {
            if (!dragging) return;
            dragging = false;
            timer.Stop();

            bool snap = !cancelled && !EscapeDown() && !ShiftDown() && currentIndex >= 0 && hwnd == dragWindow;
            Rectangle target = snap ? currentZones[currentIndex] : Rectangle.Empty;
            overlay.Hide();

            if (snap) MoveWindow(hwnd, target);
        }

        private void CancelDrag()
        {
            dragging = false;
            timer.Stop();
            currentIndex = -1;
            overlay.Hide();
        }

        private static void MoveWindow(IntPtr hwnd, Rectangle r)
        {
            if (NativeMethods.IsZoomed(hwnd)) NativeMethods.ShowWindow(hwnd, NativeMethods.SW_RESTORE);

            // Unsichtbaren Fensterrand (Win10/11-Schatten) herausrechnen.
            RECT win, vis;
            int l = 0, t = 0, rr = 0, b = 0;
            if (NativeMethods.GetWindowRect(hwnd, out win) &&
                NativeMethods.DwmGetWindowAttribute(hwnd, NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS, out vis, 16) == 0)
            {
                l = vis.Left - win.Left;
                t = vis.Top - win.Top;
                rr = win.Right - vis.Right;
                b = win.Bottom - vis.Bottom;
            }
            NativeMethods.SetWindowPos(hwnd, IntPtr.Zero,
                r.Left - l, r.Top - t, r.Width + l + rr, r.Height + t + b,
                NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE);
        }

        public void Dispose()
        {
            timer.Stop();
            if (hookStart != IntPtr.Zero) NativeMethods.UnhookWinEvent(hookStart);
            if (hookEnd != IntPtr.Zero) NativeMethods.UnhookWinEvent(hookEnd);
            overlay.Dispose();
        }
    }
}
