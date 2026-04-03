using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TextEditor
{
    public partial class MainWindow : Window
    {
        byte r = 0, g = 0, b = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void tbCon_TextChanged(object sender, TextChangedEventArgs e)
        {
            result.Content = tbCon.Text;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            string groupName = radioButton.GroupName;
            string name = radioButton.Name;
            if(groupName == "horAl")
            {
                if (name == "horAl1") result.HorizontalAlignment = HorizontalAlignment.Left;
                else if (name == "horAl2") result.HorizontalAlignment = HorizontalAlignment.Center;
                else if (name == "horAl3") result.HorizontalAlignment = HorizontalAlignment.Right;
                else if (name == "horAl4") result.HorizontalAlignment = HorizontalAlignment.Stretch;
            }
            else if (groupName == "verAl")
            {
                if (name == "verAl1") result.VerticalAlignment = VerticalAlignment.Top;
                else if (name == "verAl2") result.VerticalAlignment = VerticalAlignment.Center;
                else if (name == "verAl3") result.VerticalAlignment = VerticalAlignment.Bottom;
                else if (name == "verAl4") result.VerticalAlignment = VerticalAlignment.Stretch;
            }
            else if (groupName == "horConAl")
            {
                if (name == "horConAl1") result.HorizontalContentAlignment = HorizontalAlignment.Left;
                else if (name == "horConAl2") result.HorizontalContentAlignment = HorizontalAlignment.Center;
                else if (name == "horConAl3") result.HorizontalContentAlignment = HorizontalAlignment.Right;
                else if (name == "horConAl4") result.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            }
            else if(groupName == "verConAl")
            {
                if(name == "verConAl1") result.VerticalContentAlignment = VerticalAlignment.Top;
                else if (name == "verConAl2") result.VerticalContentAlignment = VerticalAlignment.Center;
                else if (name == "verConAl3") result.VerticalContentAlignment = VerticalAlignment.Bottom;
                else if (name == "verConAl4") result.VerticalContentAlignment = VerticalAlignment.Stretch;
            }
        }

        private void tbFontFamily_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (tbFontFamily.Text != "" && tbFontFamily.Text != null)
            {
                result.FontFamily = new FontFamily(tbFontFamily.Text);
            }
        }

        private void tbFontSize_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (tbFontSize.Text != "" && tbFontSize.Text != null)
                {
                    result.FontSize = Convert.ToDouble(tbFontSize.Text);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                tbFontSize.Text = "";
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.Name == "cbBold") result.FontWeight = FontWeights.Bold;
            else if (checkBox.Name == "cbItalic") result.FontStyle = FontStyles.Italic;
        }
        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            if (checkBox.Name == "cbBold") result.FontWeight = FontWeights.Normal;
            else if (checkBox.Name == "cbItalic") result.FontStyle = FontStyles.Normal;
        }

        private void sMarsPad_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Slider slider = (Slider)sender;
            if(slider.Name == "sMar") result.Margin = new Thickness(slider.Value);
            else if(slider.Name == "sPad") result.Padding = new Thickness(slider.Value);
            // else if (slider.Name == "sThick") result.BorderThickness = new Thickness(slider.Value);
        }

        private void sRGB_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            result.Background = new SolidColorBrush(Color.FromRgb((byte)sBgR.Value, (byte)sBgG.Value, (byte)sBgB.Value));
        }

        private void tbRGB_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if(tb.Text != "" && tb.Text != null && Convert.ToInt32(tb.Text) <= 255 && Convert.ToInt32(tb.Text) >= 0)
            {
                if (tb.Name == "tbFgR") r = Convert.ToByte(tb.Text);
                if (tb.Name == "tbFgG") g = Convert.ToByte(tb.Text);
                if (tb.Name == "tbFgB") b = Convert.ToByte(tb.Text);
            }
            
            result.Foreground = new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private void cbi_Selected(object sender, RoutedEventArgs e)
        {
            ComboBoxItem comboBoxItem = (ComboBoxItem)sender;
            switch(comboBoxItem.Name)
            {
                case "cbi1":
                    {
                        result.BorderBrush = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                        break;
                    }
                case "cbi2":
                    {
                        result.BorderBrush = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        break;
                    }
                case "cbi3":
                    {
                        result.BorderBrush = new SolidColorBrush(Color.FromRgb(0, 255, 0));
                        break;
                    }
                case "cbi4":
                    {
                        result.BorderBrush = new SolidColorBrush(Color.FromRgb(0, 0, 255));
                        break;
                    }
                case "cbi5":
                    {
                        result.BorderBrush = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                        break;
                    }
            }
        }
    }
}
