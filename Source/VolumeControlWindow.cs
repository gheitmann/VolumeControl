using System;
using System.Text;
using MediaPortal.GUI.Library;
using MediaPortal.Mixer;

namespace VolumeControl
{
    public class VolumeControlWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3362;

        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl volumeLabel = null;
        [SkinControl(6)] protected GUILabelControl barLabel = null;
        [SkinControl(7)] protected GUILabelControl statusLabel = null;

        private AEDev device;

        public VolumeControlWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\VolumeControl.xml");
        }

        /// <summary>
        /// The window shows labels only and has no focusable control. Report the
        /// volume label as focused so GUIWindowManager does not hand MOVE_UP to
        /// the topbar overlay, which would swallow all keys after the first one.
        /// </summary>
        public override int GetFocusControlId()
        {
            return 5;
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            headerLabel.Label = "Volume";
            device = new AEDev();
            UpdateDisplay();
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (device != null)
            {
                device.Dispose();
                device = null;
            }
            base.OnPageDestroy(newWindowId);
        }

        private float CurrentVolume
        {
            get
            {
                if (device == null)
                {
                    return 0f;
                }
                float volume = device.MasterVolume;
                if (volume < 0f || volume > 1f)
                {
                    return 0f;
                }
                return volume;
            }
            set
            {
                if (device == null)
                {
                    return;
                }
                if (value < 0f) value = 0f;
                if (value > 1f) value = 1f;
                device.MasterVolume = value;
            }
        }

        private void UpdateDisplay()
        {
            float volume = CurrentVolume;
            bool muted = device != null && device.Muted;

            GUIPropertyManager.SetProperty("#VolumeControl.Level", ((int)Math.Round(volume * 100)).ToString());
            GUIPropertyManager.SetProperty("#VolumeControl.Muted", muted ? "true" : "false");
            volumeLabel.Label = muted ? "Muted" : ((int)Math.Round(volume * 100)) + " %";
            barLabel.Label = BuildBar(volume);
            statusLabel.Label = "LEFT/RIGHT: 2 %   UP/DOWN: 10 %   OK: mute   BACK: exit";
        }

        private static string BuildBar(float volume)
        {
            const int width = 20;
            int filled = (int)Math.Round(volume * width);
            StringBuilder bar = new StringBuilder();
            bar.Append('[');
            for (int i = 0; i < width; i++)
            {
                bar.Append(i < filled ? '#' : '-');
            }
            bar.Append(']');
            return bar.ToString();
        }

        private void ChangeVolume(float delta)
        {
            CurrentVolume = CurrentVolume + delta;
            UpdateDisplay();
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_LEFT)
            {
                ChangeVolume(-0.02f);
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_RIGHT)
            {
                ChangeVolume(0.02f);
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_UP)
            {
                ChangeVolume(0.10f);
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_DOWN)
            {
                ChangeVolume(-0.10f);
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM)
            {
                if (device != null)
                {
                    device.Muted = !device.Muted;
                    UpdateDisplay();
                }
            }
        }

        #region ISetupForm

        public string PluginName()
        {
            return "Volume Control";
        }

        public string Description()
        {
            return "Adjust the Windows master volume and mute state.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            System.Windows.Forms.MessageBox.Show("Use the plugin window to change the volume.");
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return false;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }
}
