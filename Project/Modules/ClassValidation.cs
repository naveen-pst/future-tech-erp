using System;
using System.Collections.Generic;
using System.Text;

using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace eTrans.Modules
{
    static class ClassValidation
    {
        static public void validDate_GridCell(DataGridViewCellValidatingEventArgs e)
        {
            string tStringDate = e.FormattedValue.ToString();
            DateTime minDate = Convert.ToDateTime("11/11/1975");

            DateTime maxDate = Convert.ToDateTime("11/11/2200");
            
            if (tStringDate.ToString() != "")
            {
                try
                {
                    System.Globalization.DateTimeFormatInfo dateInfo = new System.Globalization.DateTimeFormatInfo();
                    dateInfo.ShortDatePattern = "dd/MM/yyyy";
                    DateTime tDateTime = Convert.ToDateTime(tStringDate, dateInfo);

                    if (tDateTime < minDate || tDateTime > maxDate)
                    {
                        MessageBox.Show(Form.ActiveForm, "Not a valid Valid Date.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        e.Cancel = true;
                    }
                }
                catch
                {
                    MessageBox.Show(Form.ActiveForm, "Not a valid Valid Date.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    e.Cancel = true;
                }
            }
        }

        static public bool CheckValidStringToDate(string tStringDate)
        {
            try
            {
                System.Globalization.DateTimeFormatInfo dateInfo = new System.Globalization.DateTimeFormatInfo();
                dateInfo.ShortDatePattern = "dd/MM/yyyy";
                DateTime tDateTime = Convert.ToDateTime(tStringDate, dateInfo);

                return true;
            }
            catch
            {
                return false;
            }
        }
  
        static public DateTime ConvertStringToDate(string tStringDate)
        {            
            System.Globalization.DateTimeFormatInfo dateInfo = new System.Globalization.DateTimeFormatInfo();
            dateInfo.ShortDatePattern = "dd/MM/yyyy";
            DateTime validDate = Convert.ToDateTime(tStringDate, dateInfo);
            return validDate;
        }

        static public void validAlphaNumarric_GridCell(DataGridViewCellValidatingEventArgs e)
        {
            string tStrint = e.FormattedValue.ToString();
            string strRegex ="[^a-zA-Z0-9 ]";
            Regex objRegex = new Regex(strRegex);

            if (objRegex.IsMatch(tStrint))
            {
                MessageBox.Show(Form.ActiveForm, "Spcial Charaters are not allowed..", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                e.Cancel = true;
            }
            //Regex objAlphaNumericPattern = new Regex("[^a-zA-Z0-9]");
            //return !objAlphaNumericPattern.IsMatch(strToCheck);
        }

        static public void validEmail(TextBox tTextBox)
        {
            if (tTextBox.Text.Trim() != "")
            {
                //string pattern = @"^[a-z][a-z|0-9|]*([_][a-z|0-9]+)*([.][a-z|" +
                //               @"0-9]+([_][a-z|0-9]+)*)?@[a-z][a-z|0-9|]*\.([a-z]" +
                //               @"[a-z|0-9]*(\.[a-z][a-z|0-9]*)?)$";

                string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                                @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                                @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";

                Regex objRegex = new Regex(strRegex);

                if (objRegex.IsMatch(tTextBox.Text))
                {
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "This is not a valid Email...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    tTextBox.Focus();
                }
            }
        }

        static public void validPhone(KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 45 || e.KeyChar == 40 || e.KeyChar == 41 || e.KeyChar == 32 || e.KeyChar == 43 || e.KeyChar == 40 || e.KeyChar == 41 || e.KeyChar == 42)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        static public void validQty(KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 46 || e.KeyChar == 32 || e.KeyChar == 43 || (int)e.KeyChar == 22 || (int)e.KeyChar == 3 || e.KeyChar == 17)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        public static void ClearText(Form myFormControl)
        {
            foreach (Control con in myFormControl.Controls)
            {
                if (con is ComboBox)
                    con.Text = "";
                if (con is DateTimePicker)
                    con.Text = DateTime.Now.ToString();
                if (con is TextBox)
                    con.Text = "";
                if (con is ListBox)
                    con.Text = "";

                if (con.GetType() == typeof(GroupBox))
                {
                    foreach (Control control in con.Controls)
                    {
                        if (control is TextBox)
                            control.Text = "";

                        if (control is DateTimePicker)
                            control.Text = DateTime.Now.ToString();

                        if (control is ComboBox)
                            control.Text = "";

                        if (control is ListBox)
                            control.Text = "";
                    }
                }
            }
        }

        //Enable Controls
        public static void Enable(Form myFormControl)
        {
            foreach (Control con in myFormControl.Controls)
            {
                if (con is ComboBox)
                    con.Enabled = true;
                if (con is DateTimePicker)
                    con.Enabled = true;
                if (con is TextBox)
                    con.Enabled = true;
                if (con is ListBox)
                    con.Enabled = false;

                if (con.GetType() == typeof(GroupBox))
                {
                    foreach (Control control in con.Controls)
                    {
                        if (control is TextBox)
                            control.Enabled = true;

                        if (control is DateTimePicker)
                            control.Enabled = true;

                        if (control is ComboBox)
                            control.Enabled = true;

                        if (control is ListBox)
                            control.Enabled = true;
                    }
                }
            }
        }


        static public void validPin(KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 8 || e.KeyChar == 45 || e.KeyChar == 32)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        static public void validAddress(KeyPressEventArgs e)
        {
            if ((e.KeyChar == 33) || (e.KeyChar == 34) || (e.KeyChar >= 36 && e.KeyChar <= 43) || (e.KeyChar >= 60 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 126))
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        static public void validAddressNew(KeyPressEventArgs e)
        {
            if ((e.KeyChar == 33) || (e.KeyChar == 34) || (e.KeyChar >= 36 && e.KeyChar <= 43) || (e.KeyChar >= 60 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 96) || (e.KeyChar >= 123 && e.KeyChar <= 126))
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }


        //static public void validAlphaNumarric(KeyPressEventArgs e)
        //{
        //    if ((e.KeyChar >= 65 && e.KeyChar < 92) || (e.KeyChar >= 97 && e.KeyChar < 123) || (e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 45 || e.KeyChar == 40 || e.KeyChar == 41 || e.KeyChar == 32 || e.KeyChar == 47 || e.KeyChar == 46 || e.KeyChar == 34 || e.KeyChar == 44 || e.KeyChar == 42)
        //    {
        //    }
        //    else
        //    {
        //        e.KeyChar = Convert.ToChar(0);
        //    }
        //}

        static public void validAlphaNumarric(KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 65 && e.KeyChar < 92) || (e.KeyChar >= 97 && e.KeyChar < 123) || (e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 45 || e.KeyChar == 40 || e.KeyChar == 41 || e.KeyChar == 32 || e.KeyChar == 47 || e.KeyChar == 46 || e.KeyChar == 34 || e.KeyChar == 44 || e.KeyChar == 42 || e.KeyChar == 58)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }


        static public void validURL(TextBox tTextBox)
        {
            if (tTextBox.Text.Trim() != "")
            {
                string strRegex = "^(https?://)"
                                + "?(([0-9a-z_!~*'().&=+$%-]+: )?[0-9a-z_!~*'().&=+$%-]+@)?" //user@
                                + @"(([0-9]{1,3}\.){3}[0-9]{1,3}" // IP- 199.194.52.184
                                + "|" // allows either IP or domain
                                + @"([0-9a-z_!~*'()-]+\.)*" // tertiary domain(s)- www.
                                + @"([0-9a-z][0-9a-z-]{0,61})?[0-9a-z]\." // second level domain
                                + "[a-z]{2,6})" // first level domain- .com or .museum
                                + "(:[0-9]{1,4})?" // port number- :80
                                + "((/?)|" // a slash isn't required if there is no file name
                                + "(/[0-9a-z_!~*'().;?:@&=+$,%#-]+)+/?)$";

                Regex objRegex = new Regex(strRegex);

                if (objRegex.IsMatch(tTextBox.Text))
                {
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "This is not a URL Address...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    tTextBox.Focus();
                }
            }
        }

        static public bool validFloat_Validating_SentItem(string tstring)
        {
            bool Res = true;

            if (tstring != "")
            {
                //                return Regex.IsMatch(strToCheck,"^\\d+(\\.\\d+)?$");
                string strRegex = "^\\d+(\\.\\d+)?$";

                Regex objRegex = new Regex(strRegex);

                if (objRegex.IsMatch(tstring))
                {
                    Res = true;
                }
                else
                {
                    Res = false;
                }
            }
            else
            {
                Res = false;
            }
            return (Res);
        }

        static public bool valid_Number_Validating_SentItem(string tstring)
        {
            bool Res = true;

            if (tstring != "")
            {
                //Expression ^[-+]?[1-9]\d*\.?[0]*$ 
                //Description This will check if a number is an integer. 
                //Positive integers are all the whole numbers greater than 
                //zero: 1, 2, 3, 4, 5, ... . Negative integers are all the opposites of 
                //whole numbers: -1, -2, -3,-4, -5, ... . Zero is not a whole number with either a positive or negative value, and is not an interger. Null or Empty values are not intergers.  
                //Matches 10 | -10 | +10.00 
                //Non-Matches 0 | -10.50 | 10.50              


                string strRegex = "^[-+]?[1-9]\\d*\\.?[0]*$";              

                Regex objRegex = new Regex(strRegex);

                if (objRegex.IsMatch(tstring))
                {
                    Res = true;
                }
                else
                {
                    Res = false;
                }
            }
            else
            {
                Res = false;
            }
            return (Res);
        }


        static public bool validFloat_Nagative_Also_Validating(TextBox tTextBox)
        {
            try
            {
                double tDouble = Convert.ToDouble(tTextBox.Text.Trim().ToString());
                return true;
            }
            catch (Exception ee)
            {
                return false;
            }
        }

        static public bool validFloat_Nagative_Also_Focus_Validating(TextBox tTextBox)
        {
            try
            {
                double tDouble = Convert.ToDouble(tTextBox.Text.Trim().ToString());
                return true;
            }
            catch (Exception ee)
            {
                MessageBox.Show(Form.ActiveForm, "This is not a valid Number...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                tTextBox.Focus();
                return false;
            }
        }


        static public void validFloat_Validating(TextBox tTextBox)
        {
            if (tTextBox.Text.Trim() != "")
            {
//                return Regex.IsMatch(strToCheck,"^\\d+(\\.\\d+)?$");MNM

                string strRegex = "^\\d+(\\.\\d+)?$";

                Regex objRegex = new Regex(strRegex);

                if (objRegex.IsMatch(tTextBox.Text))
                {
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "This is not a valid Number...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    tTextBox.Text = "0";
                    tTextBox.Focus();
                }
            }
        }

        static public void valid_Number_including_Neg_Validating(TextBox tTextBox)
        {
            if (tTextBox.Text.Trim() != "")
            {
                //Expression ^[-+]?\d*\.?\d*$ 
                //Description Matches any floating point 
                //numer/numeric string, including optional sign 
                //character (+ or -). Also matches empty strings. 
                //Matches 123 | +3.14159 | -3.14159 
                //Non-Matches abc | 3.4.5 | $99.95 
                
                //string strRegex = "^[-+]?\\d*\\.?\\d*$";
                string strRegex = "^[-+]?[1-9]\\d*\\.?[0]*$";

                Regex objRegex = new Regex(strRegex);

                if (objRegex.IsMatch(tTextBox.Text))
                {
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "This is not a valid Number...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    tTextBox.Focus();
                }
            }
        }
        
        
        static public void validFloat_Gridview_Validating(DataGridViewCellValidatingEventArgs e)
        {
            string tCell=e.FormattedValue.ToString();
            if (tCell != "")
            {              

                string strRegex = "^\\d+(\\.\\d+)?$";

                Regex objRegex = new Regex(strRegex);

                if (objRegex.IsMatch(tCell))
                {
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "This is not a valid Number...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    e.Cancel = true;
                }
            }
          
        }

        static public void validFloat_GridView_Keypress(DataGridViewCell tCell, KeyPressEventArgs e)
        {
            string str = tCell.Value.ToString();
              //  tTextBox.Text.ToString();
            int StrLen = str.Length;
            int CountDot = 0;

            if (StrLen > 0)
            {
                for (int i = 0; i < StrLen; i++)
                {
                    char C = Convert.ToChar(str[i]);

                    if (C.ToString() == ".")
                    {
                        CountDot++;
                    }
                }
            }

            if (CountDot > 0 && e.KeyChar == 46)
            {
                e.KeyChar = Convert.ToChar(0);
            }
            else
            {
                if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 46)
                {
                }
                else
                {
                    e.KeyChar = Convert.ToChar(0);
                }
            }
        }

        static public void DigitsOnly_Keypres(KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 || e.KeyChar > 57 ) && e.KeyChar!=8 )
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        static public void RemoveAllNextToDot(TextBox tTextBox)
        {
            string str = tTextBox.Text.ToString();
            int StrLen = str.Length;
            int CountDot = 0;
            string NewString = "";
            int DotPosition = 0;

            if (StrLen > 0)
            {
                for (int i = 0; i < StrLen; i++)
                {
                    char C = Convert.ToChar(str[i]);

                    if (C.ToString() == ".")
                    {
                        CountDot++;
                        DotPosition= i;
                        break;
                    }
                }
                if (CountDot > 0)
                {
                    NewString = str.Remove(DotPosition);
                    tTextBox.Text = NewString.ToString();
                }
            }
        }

        static public void validRs_Keypress(TextBox tTextBox, KeyPressEventArgs e)
        {
            string str = tTextBox.Text.ToString();
            int StrLen = str.Length;
            int CountDot = 0;
            int strLenAfterDot = 0;

            if (StrLen > 0)
            {
                for (int i = 0; i < StrLen; i++)
                {
                    char C = Convert.ToChar(str[i]);

                    if (C.ToString() == ".")
                    {
                        CountDot++;
                    }
                }
            }
            if (CountDot > 0)
            {
                char dot = '.';
             //   string strDot =".";

                string tTextValue = tTextBox.Text;

                //string ts = tTextValue.StartsWith('.');

                int x =   tTextValue.IndexOf(dot);
                string afterDot = tTextValue.Substring(x, StrLen-x).ToString();
                strLenAfterDot = afterDot.Length;
            }

            if (CountDot > 0 && strLenAfterDot > 2 && e.KeyChar != 8)
            {
                e.KeyChar = Convert.ToChar(0);
            }
            else if (CountDot > 0 && e.KeyChar == 46)
            {
                e.KeyChar = Convert.ToChar(0);
            }
            else
            {
                if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 46)
                {
                }
                else
                {
                    e.KeyChar = Convert.ToChar(0);
                }
            }
        }


        static public void validFloat_Keypress(TextBox tTextBox, KeyPressEventArgs e)
        {
            string str = tTextBox.Text.ToString();
            int StrLen = str.Length;
            int CountDot = 0;

            if (StrLen >0)
            {
                for (int i = 0; i < StrLen; i++)
                {
                    char C = Convert.ToChar(str[i]);

                    if (C.ToString() == ".")
                    {
                        CountDot++;
                    }
                }
            }
            if (CountDot > 0 && e.KeyChar == 46)
            {
                e.KeyChar = Convert.ToChar(0);
            }
            else
            {
                if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 46)
                {
                }
                else
                {
                    e.KeyChar = Convert.ToChar(0);
                }
            }
        }

        static public void valid_Number_Including_Minus_Keypress(TextBox tTextBox, KeyPressEventArgs e)
        {
            string str = tTextBox.Text.ToString();
            int StrLen = str.Length;
            int CountDot = 0;

            if (StrLen > 0)
            {
                for (int i = 0; i < StrLen; i++)
                {
                    char C = Convert.ToChar(str[i]);

                    if (C.ToString() == ".")
                    {
                        CountDot++;
                    }
                }
            }
            if (CountDot > 0 && e.KeyChar == 46)
            {
                e.KeyChar = Convert.ToChar(0);
            }
            else
            {
                if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 46 || e.KeyChar == 45)
                {
                }
                else
                {
                    e.KeyChar = Convert.ToChar(0);
                }
            }
        }


        static public void validFloat_Neg_Keypress(TextBox tTextBox, KeyPressEventArgs e)
        {
            string str = tTextBox.Text.ToString();
            int StrLen = str.Length;
            int CountDot = 0;

            if (StrLen > 0)
            {
                for (int i = 0; i < StrLen; i++)
                {
                    char C = Convert.ToChar(str[i]);

                    if (C.ToString() == ".")
                    {
                        CountDot++;
                    }
                }
            }
            if (CountDot > 0 && e.KeyChar == 46)
            {
                e.KeyChar = Convert.ToChar(0);
            }
            else
            {
                if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 46 || e.KeyChar == 45)
                {
                }
                else
                {
                    e.KeyChar = Convert.ToChar(0);
                }
            }
        }

       
        static public void validUserPassword(KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 65 && e.KeyChar < 91) || (e.KeyChar >= 97 && e.KeyChar < 123) || (e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 )
            {

            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        static public void eValidPhone( KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 45 || e.KeyChar == 40 || e.KeyChar == 41 || e.KeyChar == 32)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        static public void eValidNumberOnly(KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        static public void eValid_Number_Including_Neg(KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8 || e.KeyChar == 45)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }
    }
}
