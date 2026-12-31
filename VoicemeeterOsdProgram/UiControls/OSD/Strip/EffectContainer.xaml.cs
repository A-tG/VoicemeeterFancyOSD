using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using VoicemeeterOsdProgram.Types;

namespace VoicemeeterOsdProgram.UiControls.OSD.Strip;

/// <summary>
/// Interaction logic for EffectContainer.xaml.
/// Shows an input strip effect knob (Compressor, Gate, Denoiser), values are from 0 to 10
/// </summary>
public partial class EffectContainer : ContentControl, IOsdAnimatedElement
{
    private DoubleAnimation m_highlightAnim = new()
    {
        From = 1,
        To = 0.0,
        EasingFunction = new CircleEase() { EasingMode = EasingMode.EaseIn },
        Duration = new Duration(TimeSpan.FromMilliseconds(300)),
        FillBehavior = FillBehavior.Stop
    };

    public EffectContainer()
    {
        InitializeComponent();
    }

    public string Label
    {
        get => EffectSlider.Tag as string;
        set => EffectSlider.Tag = value;
    }

    public Func<bool> IsAnimationsEnabled { get; set; } = () => true;

    private void OnMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is not Slider slider) return;

        double val = 1;
        if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
        {
            val = 0.5;
        }
        else if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
        {
            val = 0.1;
        }
        if (e.Delta < 0) val *= -1;

        slider.Value += val;
    }

    private void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Slider slider) return;

        slider.Value = 0;
    }

    public void Highlight()
    {
        if (!IsAnimationsEnabled()) return;

        HighlightWrap.BeginAnimation(Border.OpacityProperty, m_highlightAnim);
    }
}
