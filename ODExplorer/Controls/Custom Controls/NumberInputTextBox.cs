using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace ODExplorer.Controls.TextBox
{
    public enum DecimalPlaces
    {
        One,
        Two,
        Three
    }
    public sealed partial class NumberInputTextBox : System.Windows.Controls.TextBox
    {

        [GeneratedRegex("[^0-9.-]+")]
        private static partial Regex NumberWithDecimals();

        [GeneratedRegex("[^0-9-]+")]
        private static partial Regex NumberWithoutDecimals();

        private readonly Regex _numberWithDecimals = NumberWithDecimals();
        private readonly Regex _numberWithOutDecimals = NumberWithoutDecimals();

        public NumberInputTextBox()
        {
            PreviewTextInput += NumberInputTextBox_PreviewTextInput;
            KeyUp += NumberInputTextBox_KeyUp;
            LostFocus += NumberInputTextBox_LostFocus;
            DataObject.AddPastingHandler(this, PastingHandler);
            Loaded += NumberInputTextBox_Loaded;
        }

        public event RoutedEventHandler? ValueChanged;

        private void NumberInputTextBox_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyText(this, Value);
        }

        private void NumberInputTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            ProcessText();
        }

        private void NumberInputTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Return)
            {
                ProcessText();
            }
        }

        private void ProcessText()
        {
            var parent = Window.GetWindow(this) as FrameworkElement;
            if (AllowDecimals)
            {
                if (double.TryParse(Text, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, null,  out var result))
                {
                    SetValue(ValueProperty, Math.Clamp(result, Minimum, Maximum));
                }
                SetText(Value);
                parent?.Focus();
                Keyboard.ClearFocus();
                ValueChanged?.Invoke(this, new());
                return;
            }
            if (int.TryParse(Text, NumberStyles.AllowThousands, null, out var intResult))
            {
                SetValue(ValueProperty, Math.Clamp(intResult, Minimum, Maximum));
                SetText(Value);
                parent?.Focus();
                Keyboard.ClearFocus();
                ValueChanged?.Invoke(this, new());
            }
        }

        /// <summary>
        /// Allow decimal places (Default : True)
        /// </summary>
        public bool AllowDecimals
        {
            get { return (bool)GetValue(AllowDecimalsProperty); }
            set { SetValue(AllowDecimalsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for AllowDecimals.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AllowDecimalsProperty =
            DependencyProperty.Register(nameof(AllowDecimals), typeof(bool), typeof(NumberInputTextBox), new PropertyMetadata(true));

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Value.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(double), typeof(NumberInputTextBox), new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Minimum.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register(nameof(Minimum), typeof(double), typeof(NumberInputTextBox), new PropertyMetadata(0d));

        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Maximum.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(NumberInputTextBox), new PropertyMetadata(double.MaxValue));

        public DecimalPlaces DecimalPlaces
        {
            get { return (DecimalPlaces)GetValue(DecimalPlacesProperty); }
            set { SetValue(DecimalPlacesProperty, value); }
        }

        // Using a DependencyProperty as the backing store for DecimalPlaces.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DecimalPlacesProperty =
            DependencyProperty.Register(nameof(DecimalPlaces), typeof(DecimalPlaces), typeof(NumberInputTextBox), new PropertyMetadata(DecimalPlaces.Two));


        public string ZeroDisplayText
        {
            get { return (string)GetValue(ZeroDisplayTextProperty); }
            set { SetValue(ZeroDisplayTextProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ZeroDisplayText.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ZeroDisplayTextProperty =
            DependencyProperty.Register(nameof(ZeroDisplayText), typeof(string), typeof(NumberInputTextBox), new PropertyMetadata(null));


        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ApplyText(d, e.NewValue);
        }

        private static void ApplyText(DependencyObject d, object value)
        {
            if (d is not NumberInputTextBox tb)
                return;

            tb.SetText((double)value);
        }

        private void SetText(double value)
        {
            if (!string.IsNullOrEmpty(ZeroDisplayText)
                && value == 0)
            {
                Text = ZeroDisplayText;
                return;
            }
            if (AllowDecimals)
            {
                switch (DecimalPlaces)
                {
                    case DecimalPlaces.One:
                        Text = $"{value:N1}";
                        return;
                    case DecimalPlaces.Three:
                        Text = $"{value:N3}";
                        return;
                    case DecimalPlaces.Two:
                    default:
                        Text = $"{value:N2}";
                        return;
                }
            }
            Text = $"{value:N0}";
        }

        private bool IsTextAllowed(string text)
        {
            if (AllowDecimals)
            {
                return !_numberWithDecimals.IsMatch(text);
            }

            return !_numberWithOutDecimals.IsMatch(text);
        }
       
        private void NumberInputTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            //if (sender is not NumberInputTextBox box)
            //{
            //    return;
            //}
            //char ch = e.Text[0];
            //if (AllowDecimals)
            //{
            //    if (char.IsDigit(ch) || ch == '.')
            //    {
            //        //Here TextBox1.Text is name of your TextBox
            //        if (ch == '.' && (string.IsNullOrEmpty(box.Text) || box.Text.Contains('.')))
            //        {
            //            e.Handled = true;
            //            return;
            //        }
            //        e.Handled = false;
            //        return;
            //    }
            //    e.Handled = true;
            //    return;
            //}
            //e.Handled = !char.IsDigit(ch);
        }
        private void PastingHandler(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not NumberInputTextBox)
            {
                e.CancelCommand();
                return;
            }
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                var text = (string)e.DataObject.GetData(typeof(string));
        
                if (!IsTextAllowed(text))
                    e.CancelCommand();
                return;
            }
            e.CancelCommand();
        }
    }
}
