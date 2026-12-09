using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace ActiveFocus {
    public sealed class BorderApp : IDisposable {
        [StructLayout(LayoutKind.Sequential)]
        internal struct RECT {
            public int Left, Top, Right, Bottom;
            public int Width { get { return Right - Left; } }
            public int Height { get { return Bottom - Top; } }
            public bool Same(RECT r) { return Left == r.Left && Top == r.Top && Right == r.Right && Bottom == r.Bottom; }
        }
        [StructLayout(LayoutKind.Sequential)]
        struct MONITORINFO { public int Size; public RECT Monitor, Work; public uint Flags; }
        [StructLayout(LayoutKind.Sequential)]
        struct POINT { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)]
        struct SIZE { public int Width, Height; }
        [StructLayout(LayoutKind.Sequential, Pack=1)]
        struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [StructLayout(LayoutKind.Sequential)]
        struct BITMAPINFO {
            public uint Size; public int Width, Height; public ushort Planes, BitCount;
            public uint Compression, SizeImage; public int XPelsPerMeter, YPelsPerMeter;
            public uint ClrUsed, ClrImportant, Colors;
        }
        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        delegate IntPtr WindowProc(IntPtr hwnd, uint msg, IntPtr wp, IntPtr lp);
        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        delegate void WinEventProc(IntPtr hook, uint eventType, IntPtr hwnd, int objectId,
            int childId, uint eventThread, uint eventTime);
        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
        struct WNDCLASS {
            public uint style;
            public WindowProc lpfnWndProc;
            public int cbClsExtra, cbWndExtra;
            public IntPtr hInstance, hIcon, hCursor, hbrBackground;
            [MarshalAs(UnmanagedType.LPWStr)] public string lpszMenuName, lpszClassName;
        }
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr hwnd, uint command);
        [DllImport("user32.dll")]
        static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr module,
            WinEventProc callback, uint processId, uint threadId, uint flags);
        [DllImport("user32.dll")] static extern bool UnhookWinEvent(IntPtr hook);
        [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
        [DllImport("user32.dll", EntryPoint="GetMonitorInfoW")] static extern bool GetMonitorInfo(IntPtr mon, ref MONITORINFO info);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd, out RECT r);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)]
        static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string className, string windowName);
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd, out RECT r);
        [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr hwnd, ref POINT point);
        [DllImport("user32.dll")] static extern int FillRect(IntPtr dc, ref RECT r, IntPtr brush);
        [DllImport("user32.dll")] static extern bool InvalidateRect(IntPtr hwnd, IntPtr r, bool erase);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr hwnd);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr hwnd);
        [DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("dwmapi.dll", EntryPoint="DwmGetWindowAttribute")] static extern int GetDwmInt(IntPtr hwnd, int attr, out int value, int size);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd, StringBuilder name, int max);
        [DllImport("user32.dll", EntryPoint="GetWindowLongW", ExactSpelling=true)]
        static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out RECT r, int size);
        [DllImport("user32.dll", SetLastError=true)] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] static extern IntPtr GetModuleHandle(string name);
        [DllImport("gdi32.dll", SetLastError=true)] static extern IntPtr CreateSolidBrush(uint color);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
        [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern ushort RegisterClass(ref WNDCLASS wc);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern bool UnregisterClass(string name, IntPtr instance);
        [DllImport("user32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        static extern IntPtr CreateWindowEx(uint ex, string cls, string name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern IntPtr DefWindowProc(IntPtr hwnd, uint msg, IntPtr wp, IntPtr lp);
        [DllImport("user32.dll", SetLastError=true)] static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint key, byte alpha, uint flags);
        [DllImport("user32.dll", SetLastError=true)] static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int w, int h, uint flags);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hwnd, int cmd);
        [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr hwnd);
        [DllImport("gdi32.dll", SetLastError=true)] static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll", SetLastError=true)] static extern IntPtr CreateDIBSection(IntPtr dc, ref BITMAPINFO info, uint usage, out IntPtr bits, IntPtr section, uint offset);
        [DllImport("gdi32.dll", SetLastError=true)] static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
        [DllImport("user32.dll", SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr dstDC, ref POINT dst, ref SIZE size, IntPtr srcDC, ref POINT src, uint key, ref BLENDFUNCTION blend, uint flags);

        // WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW |
        // WS_EX_LAYERED | WS_EX_NOACTIVATE. Layered + transparent passes mouse input through.
        const uint ExStyle = 0x00000020 | 0x00000080 | 0x00080000 | 0x08000000;
        const uint WS_POPUP = 0x80000000;
        const uint SWP_NOSIZE = 0x0001, SWP_NOMOVE = 0x0002;
        const uint SWP_NOACTIVATE = 0x0010, SWP_SHOWWINDOW = 0x0040, SWP_NOOWNERZORDER = 0x0200;
        const uint EVENT_SYSTEM_MOVESIZESTART = 0x000A, EVENT_SYSTEM_MOVESIZEEND = 0x000B;
        const uint WINEVENT_OUTOFCONTEXT = 0;
        const uint GW_HWNDPREV = 3;
        const int ERROR_ACCESS_DENIED = 5, ERROR_INVALID_WINDOW_HANDLE = 1400;
        readonly IntPtr[] bars = new IntPtr[4];
        readonly string className = "ActiveFocus_" + Guid.NewGuid().ToString("N");
        int thickness;
        Color color;
        int interval, opacity, cornerRadius, focusDelay, fadeIn;
        bool traceFocus;
        IntPtr observedForeground;
        string observedClass = "", observedProcess = "";
        readonly BindingList<ForegroundObservation> foregroundHistory = new();
        const int ForegroundHistoryLimit = 100;
        bool candidateEligible, candidateReady;
        int candidateSince, fadeSince;
        IntPtr glow;
        int glowWidth, glowHeight, glowRadius, glowAlpha = -1;
        IntPtr glowDC, glowBitmap, glowPrevious;
        bool glowMode, windowMode;
        Settings settings;
        WindowProc proc; // Keep the native callback alive until all windows are destroyed.
        WinEventProc moveSizeProc;
        IntPtr moveSizeHook, movingWindow;
        IntPtr instance, brush;
        bool registered, visible, paused, editingSettings;
        RECT last;
        IntPtr lastForeground;
        int lastRadius;
        Timer timer;
        NotifyIcon tray;
        Icon trayIcon;
        ContextMenuStrip menu;

        BorderApp(Settings settings) => SetSettings(settings);

        void SetSettings(Settings settings) {
            this.settings = settings;
            windowMode = Settings.Is(settings.Mode, "Window");
            glowMode = Settings.Is(settings.Style, "Glow");
            color = ColorTranslator.FromHtml(settings.Color);
            thickness = settings.Thickness;
            interval = settings.Interval;
            opacity = settings.Opacity;
            cornerRadius = settings.CornerRadius;
            focusDelay = settings.FocusDelay;
            fadeIn = settings.FadeIn;
            traceFocus = settings.TraceFocus;
        }
        internal static void Run(Settings settings) {
            // Per-monitor DPI aware v2, so coordinates remain physical pixels even with mixed DPI.
            IntPtr previous = SetThreadDpiAwarenessContext(new IntPtr(-4));
            if (previous == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            try {
                using var app = new BorderApp(settings);
                app.Initialize();
                Application.Run();
            } finally { SetThreadDpiAwarenessContext(previous); }
        }
        void Initialize() {
            instance = GetModuleHandle(null);
            brush = CreateBorderBrush(color);
            proc = HandleMessage;
            WNDCLASS wc = new WNDCLASS();
            wc.style = 0x0003; // CS_HREDRAW | CS_VREDRAW
            wc.lpfnWndProc = proc; wc.hInstance = instance; wc.lpszClassName = className;
            if (RegisterClass(ref wc) == 0) throw new Win32Exception(Marshal.GetLastWin32Error());
            registered = true;
            for (int i = 0; i < bars.Length; i++) {
                bars[i] = CreateWindowEx(ExStyle, className, "", WS_POPUP, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, instance, IntPtr.Zero);
                if (bars[i] == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                if (!SetLayeredWindowAttributes(bars[i], 0, 255, 2)) throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            // Separate HWND: SetLayeredWindowAttributes and UpdateLayeredWindow
            // cannot be mixed on the same layered window without resetting its style.
            glow = CreateWindowEx(ExStyle, className, "", WS_POPUP, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, instance, IntPtr.Zero);
            if (glow == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            menu = new ContextMenuStrip();
            ToolStripMenuItem settingsItem = new ToolStripMenuItem("Settings…");
            ToolStripMenuItem pauseItem = new ToolStripMenuItem("Pause") { Checked = paused };
            ToolStripMenuItem aboutItem = new ToolStripMenuItem("About…");
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            settingsItem.Click += delegate { OpenSettings(); };
            pauseItem.Click += delegate { paused = !paused; pauseItem.Checked = paused; candidateEligible = false; if (paused) HideBars(); };
            aboutItem.Click += delegate {
                using var dialogIcon = LoadAppIcon(SystemInformation.IconSize);
                using var dialog = new AboutDialog { Icon = dialogIcon };
                dialog.ShowDialog();
            };
            exitItem.Click += delegate { Application.ExitThread(); };
            menu.Items.AddRange(new ToolStripItem[] {settingsItem, pauseItem, new ToolStripSeparator(), aboutItem, exitItem});
            trayIcon = LoadAppIcon(SystemInformation.SmallIconSize);
            tray = new NotifyIcon();
            tray.Icon = trayIcon; tray.Text = "ActiveFocus"; tray.ContextMenuStrip = menu; tray.Visible = true;
            timer = new Timer(); timer.Interval = interval;
            timer.Tick += delegate {
                try { Update(); UpdateTimerInterval(); }
                catch (Exception ex) { AppLog.Error(ex); Application.ExitThread(); }
            };
            // Out-of-context notifications arrive on this UI thread.
            moveSizeProc = HandleMoveSize;
            moveSizeHook = SetWinEventHook(EVENT_SYSTEM_MOVESIZESTART, EVENT_SYSTEM_MOVESIZEEND,
                IntPtr.Zero, moveSizeProc, 0, 0, WINEVENT_OUTOFCONTEXT);
            if (moveSizeHook == IntPtr.Zero)
                AppLog.Write("Could not register window move/resize notifications.");
            timer.Start();
            Update();
            UpdateTimerInterval();
        }
        static Icon LoadAppIcon(Size size) {
            using var stream = typeof(BorderApp).Assembly.GetManifestResourceStream("ActiveFocus.ico");
            return new Icon(stream, size);
        }
        void HandleMoveSize(IntPtr hook, uint eventType, IntPtr hwnd, int objectId,
            int childId, uint eventThread, uint eventTime) {
            if (hwnd == IntPtr.Zero || objectId != 0 || childId != 0) return;
            if (eventType == EVENT_SYSTEM_MOVESIZESTART) {
                if (hwnd != GetForegroundWindow()) return;
                movingWindow = hwnd;
                candidateEligible = false;
                if (visible) HideBars();
            } else if (eventType == EVENT_SYSTEM_MOVESIZEEND && movingWindow == hwnd) {
                movingWindow = IntPtr.Zero;
                // Recheck focus and geometry on the next tick using the usual delay and fade.
                timer.Interval = Math.Min(interval, 16);
            }
        }
        void OpenSettings() {
            if (editingSettings) return;
            editingSettings = true;
            try {
                HideBars();
                candidateEligible = false;
                using var dialogIcon = LoadAppIcon(SystemInformation.IconSize);
                using var dialog = new SettingsDialog(settings, ApplySettings, foregroundHistory) { Icon = dialogIcon };
                dialog.ShowDialog();
            } finally { editingSettings = false; }
        }
        static IntPtr CreateBorderBrush(Color color) {
            uint rgb = (uint)(color.R | (color.G << 8) | (color.B << 16));
            IntPtr brush = CreateSolidBrush(rgb);
            if (brush == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            return brush;
        }
        void ApplySettings(Settings next) {
            IntPtr nextBrush = CreateBorderBrush(ColorTranslator.FromHtml(next.Color));
            try {
                next.Save();
            } catch {
                DeleteObject(nextBrush);
                throw;
            }

            HideBars();
            candidateEligible = false;
            ReleaseGlowBitmap();
            DeleteObject(brush);
            brush = nextBrush;
            bool wasWindowMode = windowMode;
            SetSettings(next);
            if (!wasWindowMode && windowMode) {
                // The same overlay windows are reused in Active Window mode.
                SetOverlayPosition(glow, HWND_NOTOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
                foreach (IntPtr bar in bars)
                    SetOverlayPosition(bar, HWND_NOTOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
            }
            foreach (IntPtr bar in bars) InvalidateRect(bar, IntPtr.Zero, true);
            UpdateTimerInterval();
        }
        IntPtr HandleMessage(IntPtr hwnd, uint msg, IntPtr wp, IntPtr lp) {
            if (msg == 0x0084) return new IntPtr(-1); // WM_NCHITTEST: HTTRANSPARENT
            if (msg == 0x0021) return new IntPtr(3);  // WM_MOUSEACTIVATE: MA_NOACTIVATE
            // Paint the bars with the current brush so Apply can change their color.
            if (msg == 0x0014 && hwnd != glow && GetClientRect(hwnd, out RECT bounds))
                return new IntPtr(FillRect(wp, ref bounds, brush)); // WM_ERASEBKGND
            return DefWindowProc(hwnd, msg, wp, lp);
        }
        void HideBars() {
            foreach (IntPtr bar in bars) if (bar != IntPtr.Zero) ShowWindow(bar, 0);
            if (glow != IntPtr.Zero) ShowWindow(glow, 0);
            visible = false;
        }
        static string ForegroundClass(IntPtr hwnd) {
            if (hwnd == IntPtr.Zero) return "";
            StringBuilder name = new StringBuilder(256);
            GetClassName(hwnd, name, name.Capacity);
            return name.ToString();
        }
        static string ForegroundProcess(IntPtr hwnd) {
            if (hwnd == IntPtr.Zero) return "";
            uint pid;
            if (GetWindowThreadProcessId(hwnd, out pid) == 0 || pid == 0) return "";
            try {
                using (System.Diagnostics.Process process = System.Diagnostics.Process.GetProcessById((int)pid)) {
                    return process.ProcessName;
                }
            } catch (ArgumentException) { return ""; }
              catch (InvalidOperationException) { return ""; }
              catch (Win32Exception) { return ""; }
              catch (System.Security.SecurityException) { return ""; }
        }
        static bool IsShellSurfaceProcess(string name) {
            // Do not exclude explorer.exe or ApplicationFrameHost.exe: they also
            // host real application windows. Dedicated shell UI hosts only.
            return String.Equals(name, "ShellExperienceHost", StringComparison.OrdinalIgnoreCase) // Shell flyouts such as notifications.
                || String.Equals(name, "ShellHost", StringComparison.OrdinalIgnoreCase) // Windows 11 shell surfaces such as Quick Settings.
                || String.Equals(name, "StartMenuExperienceHost", StringComparison.OrdinalIgnoreCase) // Start menu.
                || String.Equals(name, "SearchHost", StringComparison.OrdinalIgnoreCase); // Windows Search panel.
        }
        bool GetTarget(IntPtr hwnd, out RECT r) {
            r = new RECT();
            if (hwnd == IntPtr.Zero || hwnd == GetShellWindow() || !IsWindowVisible(hwnd) || IsIconic(hwnd)) return false;
            if (IsShellSurfaceProcess(observedProcess)) return false;
            if (settings.IsExcluded(observedProcess, observedClass)) return false;
            // Shell surfaces and transient menus are not application windows.
            // Do not exclude generic CoreWindow classes used by normal apps.
            switch (observedClass) {
                case "Progman": // Desktop shell window behind application windows.
                case "WorkerW": // Desktop worker window, such as a wallpaper layer.
                case "Shell_TrayWnd": // Taskbar on the primary display.
                case "Shell_SecondaryTrayWnd": // Taskbar on an additional display.
                case "NotifyIconOverflowWindow": // Hidden notification icons flyout.
                case "TopLevelWindowForOverflowXamlIsland": // XAML host for the taskbar overflow flyout.
                case "XamlExplorerHostIslandWindow": // Explorer's XAML shell host, for example during taskbar activation.
                case "TrayNotifyWnd": // Taskbar notification area containing system tray icons.
                case "ControlCenterWindow": // Quick Settings panel, such as the Wi-Fi and volume controls.
                case "Shell_InputSwitchTopLevelWindow": // Keyboard layout picker opened with Win+Space.
                case "MultitaskingViewFrame": // Task View opened with Win+Tab.
                case "TaskSwitcherWnd": // App switcher opened with Alt+Tab.
                case "tooltips_class32": // Standard tooltip shown when hovering over a control.
                case "#32768": // Standard Win32 popup menu, such as a right-click context menu.
                    return false;
            }
            // GWL_EXSTYLE returns a 32-bit style mask on both x86 and x64.
            const int GWL_EXSTYLE = -20;
            const int WS_EX_TOOLWINDOW = 0x00000080;
            const int WS_EX_APPWINDOW = 0x00040000;
            const int WS_EX_NOACTIVATE = 0x08000000;
            int ex = GetWindowLong(hwnd, GWL_EXSTYLE);
            if ((ex & WS_EX_NOACTIVATE) != 0) return false;
            if ((ex & WS_EX_TOOLWINDOW) != 0 && (ex & WS_EX_APPWINDOW) == 0) return false;
            // Do not require a caption or unowned HWND: normal dialogs and
            // applications with custom title bars should remain eligible.
            // DWM bounds exclude invisible resize borders. Fallback uses the Win32 rectangle.
            if (DwmGetWindowAttribute(hwnd, 9, out RECT frame, Marshal.SizeOf<RECT>()) != 0 &&
                !GetWindowRect(hwnd, out frame)) return false;

            IntPtr monitor = MonitorFromWindow(hwnd, 2); // MONITOR_DEFAULTTONEAREST
            MONITORINFO info = new MONITORINFO { Size = Marshal.SizeOf<MONITORINFO>() };
            bool hasMonitor = monitor != IntPtr.Zero && GetMonitorInfo(monitor, ref info);
            if (hasMonitor && Covers(frame, info.Monitor) && ClientCoversMonitor(hwnd, info.Monitor))
                return false;
            if (!windowMode && !hasMonitor) return false;

            if (windowMode && hasMonitor && frame.Top < info.Work.Top &&
                info.Work.Top > info.Monitor.Top && IsZoomed(hwnd)) {
                // Explorer can report part of its maximized frame behind a top taskbar.
                if (TryGetTopTaskbarBottom("Shell_TrayWnd", info, frame, out int bottom) ||
                    TryGetTopTaskbarBottom("Shell_SecondaryTrayWnd", info, frame, out bottom))
                    frame.Top = bottom;
            }

            r = windowMode ? frame : info.Monitor;
            return r.Width >= 3 && r.Height >= 3;
        }
        static bool TryGetTopTaskbarBottom(string className, MONITORINFO info, RECT frame, out int bottom) {
            for (IntPtr taskbar = FindWindowEx(IntPtr.Zero, IntPtr.Zero, className, null);
                 taskbar != IntPtr.Zero;
                 taskbar = FindWindowEx(IntPtr.Zero, taskbar, className, null)) {
                if (!IsWindowVisible(taskbar) || !GetWindowRect(taskbar, out RECT bounds)) continue;
                if (OverlapsTopTaskbar(bounds, info.Monitor, info.Work, frame)) {
                    bottom = bounds.Bottom;
                    return true;
                }
            }
            bottom = 0;
            return false;
        }
        internal static bool OverlapsTopTaskbar(RECT taskbar, RECT monitor, RECT work, RECT frame) =>
            taskbar.Top <= monitor.Top && taskbar.Bottom > monitor.Top &&
            taskbar.Bottom <= work.Top && taskbar.Left < monitor.Right && taskbar.Right > monitor.Left &&
            frame.Top < taskbar.Bottom && frame.Bottom > taskbar.Top &&
            frame.Left < taskbar.Right && frame.Right > taskbar.Left;

        internal static bool Covers(RECT bounds, RECT monitor) =>
            bounds.Left <= monitor.Left && bounds.Top <= monitor.Top &&
            bounds.Right >= monitor.Right && bounds.Bottom >= monitor.Bottom;

        static bool ClientCoversMonitor(IntPtr hwnd, RECT monitor) {
            // A maximized framed window can cover the display while its client area stops at the frame.
            if (!GetClientRect(hwnd, out RECT client)) return false;
            POINT start = new POINT { X = client.Left, Y = client.Top };
            POINT end = new POINT { X = client.Right, Y = client.Bottom };
            if (!ClientToScreen(hwnd, ref start) || !ClientToScreen(hwnd, ref end)) return false;
            RECT screen = new RECT {
                Left = Math.Min(start.X, end.X), Top = Math.Min(start.Y, end.Y),
                Right = Math.Max(start.X, end.X), Bottom = Math.Max(start.Y, end.Y)
            };
            return Covers(screen, monitor);
        }
        static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);

        IntPtr GetOverlayPredecessor(IntPtr target) {
            // The overlay used to always use HWND_TOPMOST, which could draw the
            // highlight over unrelated windows already in front of the target.
            // Inserting it directly above the target preserves those windows' order.
            // Use the window immediately above the target, skipping our own overlays.
            // A zero predecessor is HWND_TOP.
            IntPtr predecessor = GetWindow(target, GW_HWNDPREV);
            while (predecessor != IntPtr.Zero && (predecessor == glow || Array.IndexOf(bars, predecessor) >= 0))
                predecessor = GetWindow(predecessor, GW_HWNDPREV);
            return predecessor;
        }
        bool PlaceOverlay(IntPtr overlay, IntPtr insertAfter, int x, int y, int w, int h) {
            return SetOverlayPosition(overlay, insertAfter, x, y, w, h, SWP_SHOWWINDOW);
        }
        bool SetOverlayPosition(IntPtr overlay, IntPtr insertAfter, int x, int y, int w, int h, uint flags) {
            uint positionFlags = SWP_NOACTIVATE | SWP_NOOWNERZORDER | flags;
            if (SetWindowPos(overlay, insertAfter, x, y, w, h, positionFlags))
                return true;
            int error = Marshal.GetLastWin32Error();
            if (error == ERROR_ACCESS_DENIED && insertAfter != HWND_TOPMOST && insertAfter != HWND_NOTOPMOST) {
                // For example, positioning the overlay relative to Task Manager's Z-order
                // neighbor can be denied while positioning it with HWND_TOPMOST succeeds.
                if (SetWindowPos(overlay, HWND_TOPMOST, x, y, w, h, positionFlags))
                    return true;
                error = Marshal.GetLastWin32Error();
            }
            if (IsRecoverableOverlayError(error)) return false;
            throw new Win32Exception(error);
        }
        void RestoreOverlayOrder(IntPtr target, IntPtr insertAfter) {
            if (glowMode) {
                if (GetWindow(target, GW_HWNDPREV) != glow)
                    SetOverlayPosition(glow, insertAfter, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
                return;
            }
            IntPtr current = target;
            foreach (IntPtr bar in bars) {
                current = GetWindow(current, GW_HWNDPREV);
                if (current != bar) {
                    foreach (IntPtr overlay in bars)
                        if (!SetOverlayPosition(overlay, insertAfter, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE))
                            return;
                    return;
                }
            }
        }
        // The desktop can reject drawing, or a Z-order neighbor can disappear between ticks.
        internal static bool IsRecoverableOverlayError(int error) =>
            error == ERROR_ACCESS_DENIED || error == ERROR_INVALID_WINDOW_HANDLE;
        // Corner preference is not the effective DWM clipping radius.
        // Approximate Windows 11 geometry, with a manual override for custom windows.
        int GetCornerRadius(IntPtr hwnd, RECT r) {
            if (!windowMode || IsZoomed(hwnd) || cornerRadius == 0) return 0;
            uint dpi = GetDpiForWindow(hwnd);
            if (dpi == 0) dpi = 96;
            double scale = dpi / 96.0;
            int logicalRadius = cornerRadius;
            if (logicalRadius < 0) {
                int preference;
                int hr = GetDwmInt(hwnd, 33, out preference, 4); // DWMWA_WINDOW_CORNER_PREFERENCE
                if (hr == 0 && preference == 1) return 0; // DWMWCP_DONOTROUND
                logicalRadius = (hr == 0 && preference == 3) ? 4 : 8;
                // Snapped windows normally have square corners. There is no public
                // effective snap/corner query; use contact with work-area edges.
                IntPtr mon = MonitorFromWindow(hwnd, 2);
                MONITORINFO info = new MONITORINFO(); info.Size = Marshal.SizeOf(typeof(MONITORINFO));
                if (mon != IntPtr.Zero && GetMonitorInfo(mon, ref info)) {
                    int tolerance = Math.Max(2, (int)Math.Ceiling(3 * scale));
                    bool left = Math.Abs(r.Left - info.Work.Left) <= tolerance;
                    bool right = Math.Abs(r.Right - info.Work.Right) <= tolerance;
                    bool top = Math.Abs(r.Top - info.Work.Top) <= tolerance;
                    bool bottom = Math.Abs(r.Bottom - info.Work.Bottom) <= tolerance;
                    if ((left && right) || (top && bottom) || ((left || right) && (top || bottom))) return 0;
                    // Full-screen windows may include the taskbar area.
                    if (r.Same(info.Monitor)) return 0;
                }
            }
            return Math.Min((int)Math.Round(logicalRadius * scale), Math.Min(r.Width / 2, r.Height / 2));
        }
        // Supersampled quarter-circle coverage, for smooth antialiased corners.
        // distance is the pixel's distance from the left or right edge.
        static double CornerCoverage(int distance, int y, int radius) {
            if (radius <= 0 || distance >= radius || y >= radius) return 1.0;
            int inside = 0;
            const int samples = 4;
            for (int sy = 0; sy < samples; sy++) {
                double dy = radius - (y + (sy + 0.5) / samples);
                for (int sx = 0; sx < samples; sx++) {
                    double dx = radius - (distance + (sx + 0.5) / samples);
                    if (dx * dx + dy * dy <= (double)radius * radius) inside++;
                }
            }
            return inside / (double)(samples * samples);
        }
        // Keep the premultiplied BGRA bitmap cached across fade frames.
        void ReleaseGlowBitmap() {
            if (glowDC != IntPtr.Zero && glowPrevious != IntPtr.Zero && glowPrevious != new IntPtr(-1))
                SelectObject(glowDC, glowPrevious);
            if (glowBitmap != IntPtr.Zero) DeleteObject(glowBitmap);
            if (glowDC != IntPtr.Zero) DeleteDC(glowDC);
            glowDC = glowBitmap = glowPrevious = IntPtr.Zero;
            glowWidth = glowHeight = glowRadius = 0;
            glowAlpha = -1;
        }
        void EnsureGlowBitmap(int w, int h, int radius) {
            if (glowDC != IntPtr.Zero && w == glowWidth && h == glowHeight && radius == glowRadius) return;
            ReleaseGlowBitmap();
            IntPtr dc = CreateCompatibleDC(IntPtr.Zero);
            if (dc == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            IntPtr bitmap = IntPtr.Zero, previous = IntPtr.Zero;
            try {
                BITMAPINFO info = new BITMAPINFO();
                info.Size = 40; info.Width = w; info.Height = -h; info.Planes = 1; info.BitCount = 32;
                IntPtr bits;
                bitmap = CreateDIBSection(dc, ref info, 0, out bits, IntPtr.Zero, 0);
                if (bitmap == IntPtr.Zero || bits == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                previous = SelectObject(dc, bitmap);
                if (previous == IntPtr.Zero || previous == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error());
                int[] pixels = new int[checked(w*h)];
                for (int y = 0; y < h; y++) {
                    double fade = h == 1 ? 1.0 : Math.Pow(1.0 - (double)y/(h-1), 1.7);
                    // A slightly lighter core gives the impression of a luminous line.
                    double core = 0.30 * Math.Exp(-y/1.3);
                    int red = (int)Math.Round(color.R + (255-color.R)*core);
                    int green = (int)Math.Round(color.G + (255-color.G)*core);
                    int blue = (int)Math.Round(color.B + (255-color.B)*core);
                    int a = (int)Math.Round(255.0 * opacity/100.0 * fade);
                    int pixel = unchecked((int)((uint)a << 24)) | ((red*a/255) << 16) | ((green*a/255) << 8) | (blue*a/255);
                    for (int x = 0; x < w; x++) pixels[y*w+x] = pixel;
                    if (y < radius) {
                        for (int x = 0; x < radius; x++) {
                            int ca = (int)Math.Round(a * CornerCoverage(x, y, radius));
                            // UpdateLayeredWindow requires premultiplied BGRA.
                            int cp = unchecked((int)((uint)ca << 24)) | ((red*ca/255) << 16) | ((green*ca/255) << 8) | (blue*ca/255);
                            pixels[y*w+x] = cp;
                            pixels[y*w+w-1-x] = cp;
                        }
                    }
                }
                Marshal.Copy(pixels, 0, bits, pixels.Length);
                glowDC = dc; glowBitmap = bitmap; glowPrevious = previous;
                glowWidth = w; glowHeight = h; glowRadius = radius;
                dc = bitmap = previous = IntPtr.Zero; // ownership transferred
            } finally {
                if (previous != IntPtr.Zero && previous != new IntPtr(-1)) SelectObject(dc, previous);
                if (bitmap != IntPtr.Zero) DeleteObject(bitmap);
                if (dc != IntPtr.Zero) DeleteDC(dc);
            }
        }
        bool PlaceGlow(RECT r, int h, int radius, int alpha, IntPtr insertAfter) {
            int w = r.Width;
            EnsureGlowBitmap(w, h, radius);
            if (alpha != glowAlpha) {
                POINT dst = new POINT(); dst.X = r.Left; dst.Y = r.Top;
                POINT src = new POINT();
                SIZE size = new SIZE(); size.Width = w; size.Height = h;
                BLENDFUNCTION blend = new BLENDFUNCTION();
                blend.SourceConstantAlpha = (byte)alpha; blend.AlphaFormat = 1;
                if (!UpdateLayeredWindow(glow, IntPtr.Zero, ref dst, ref size, glowDC, ref src, 0, ref blend, 2)) {
                    int error = Marshal.GetLastWin32Error();
                    if (IsRecoverableOverlayError(error)) {
                        glowAlpha = -1;
                        return false;
                    }
                    throw new Win32Exception(error);
                }
                glowAlpha = alpha;
            }
            return PlaceOverlay(glow, insertAfter, r.Left, r.Top, w, h);
        }
        // Ease-out: visible quickly, then gently settle at the configured opacity.
        static int FadeAlpha(int elapsed, int duration) {
            if (duration <= 0 || elapsed >= duration) return 255;
            double t = Math.Max(0, elapsed) / (double)duration;
            return Math.Min(254, (int)Math.Round(255 * (1 - (1 - t) * (1 - t))));
        }
        void UpdateTimerInterval() {
            // Faster polling only while confirming focus or animating; return to
            // the configured polling rate once the target is stable.
            bool transitioning = candidateEligible && (!candidateReady || (glowMode && glowAlpha < 255));
            int desired = transitioning ? Math.Min(interval, 16) : interval;
            if (timer.Interval != desired) timer.Interval = desired;
        }
        void Update() {
            IntPtr foreground = GetForegroundWindow();
            bool changed = foreground != observedForeground;
            if (changed) {
                // Never move the visible glow to an unconfirmed foreground HWND.
                if (visible) HideBars();
                observedForeground = foreground;
                observedClass = ForegroundClass(foreground);
                observedProcess = ForegroundProcess(foreground);
                candidateEligible = false;
                if (foreground != IntPtr.Zero) {
                    if (foregroundHistory.Count == ForegroundHistoryLimit)
                        foregroundHistory.RemoveAt(ForegroundHistoryLimit - 1);
                    foregroundHistory.Insert(0, new ForegroundObservation(
                        DateTime.Now, foreground, observedProcess, observedClass));
                }
            } else if (foreground != IntPtr.Zero && observedProcess.Length == 0) {
                // A process may be starting or exiting. Retry an unresolved ID.
                observedProcess = ForegroundProcess(foreground);
                if (observedProcess.Length > 0)
                    foregroundHistory[0] = foregroundHistory[0] with { ProcessName = observedProcess };
            }
            if (paused || (menu != null && menu.Visible)) {
                if (visible) HideBars();
                candidateEligible = false;
                return;
            }
            if (movingWindow != IntPtr.Zero) {
                if (foreground == movingWindow) return;
                // Focus can leave a window that closes during a move.
                if (foreground != IntPtr.Zero) movingWindow = IntPtr.Zero;
            }
            int now = Environment.TickCount;
            RECT r;
            bool eligible = GetTarget(foreground, out r);
            if (traceFocus && (changed || eligible != candidateEligible)) {
                AppLog.Write(string.Format("{0:HH:mm:ss.fff} HWND=0x{1:X} Process={2} Class={3} Eligible={4}",
                    DateTime.Now, foreground.ToInt64(), observedProcess, observedClass, eligible));
            }
            if (!eligible) {
                candidateEligible = false;
                if (visible) HideBars();
                return;
            }
            if (!candidateEligible) {
                candidateEligible = true;
                candidateSince = now;
                candidateReady = false;
            }
            if (!candidateReady) {
                if (unchecked(now - candidateSince) < focusDelay) return;
                candidateReady = true;
                fadeSince = now;
            }
            int radius = glowMode ? GetCornerRadius(foreground, r) : 0;
            // Recheck after querying metadata; focus may have changed meanwhile.
            if (GetForegroundWindow() != foreground) {
                candidateEligible = false;
                if (visible) HideBars();
                return;
            }
            int alpha = glowMode ? FadeAlpha(unchecked(now - fadeSince), fadeIn) : 255;
            // A top-aligned taskbar can cover the highlight at the monitor's top edge.
            IntPtr insertAfter = windowMode ? GetOverlayPredecessor(foreground) : HWND_TOPMOST;
            if (visible && foreground == lastForeground && r.Same(last) && radius == lastRadius
                && (!glowMode || alpha == glowAlpha)) {
                if (windowMode) RestoreOverlayOrder(foreground, insertAfter);
                return;
            }
            int t = Math.Min(thickness, Math.Min((r.Width - 1) / 2, (r.Height - 1) / 2));
            // The border uses four narrow windows.
            bool placed = glowMode
                ? PlaceGlow(r, Math.Min(thickness, r.Height), radius, alpha, insertAfter)
                : PlaceOverlay(bars[0], insertAfter, r.Left, r.Top, r.Width, t)
                    && PlaceOverlay(bars[1], insertAfter, r.Left, r.Bottom - t, r.Width, t)
                    && PlaceOverlay(bars[2], insertAfter, r.Left, r.Top + t, t, r.Height - 2*t)
                    && PlaceOverlay(bars[3], insertAfter, r.Right - t, r.Top + t, t, r.Height - 2*t);
            if (!placed) {
                HideBars();
                candidateEligible = false;
                return;
            }
            last = r; lastRadius = radius; lastForeground = foreground; visible = true;
        }
        public void Dispose() {
            if (moveSizeHook != IntPtr.Zero) UnhookWinEvent(moveSizeHook);
            if (timer != null) { timer.Stop(); timer.Dispose(); }
            if (tray != null) { tray.Visible = false; tray.Dispose(); }
            trayIcon?.Dispose();
            if (menu != null) menu.Dispose();
            foreach (IntPtr bar in bars) if (bar != IntPtr.Zero) DestroyWindow(bar);
            if (glow != IntPtr.Zero) DestroyWindow(glow);
            ReleaseGlowBitmap();
            if (registered) UnregisterClass(className, instance);
            if (brush != IntPtr.Zero) DeleteObject(brush);
            GC.KeepAlive(proc);
            GC.KeepAlive(moveSizeProc);
        }
    }
}
