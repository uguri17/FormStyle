using System;
using System.Windows.Forms;

namespace FormStyle
{
    class MainApp:Form
    {
        static void form_MouseDown(object sender, MouseEventArgs e)
        {
            Form form = (Form)sender;
            if (e.Button == MouseButtons.Left)
            {
                form.MaximizeBox = true;
                form.MinimizeBox = true;
                form.Text = "최소화/최대화 버튼이 활성화되었습니다.";
            }
            else if (e.Button == MouseButtons.Right)
            {
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.Text = "최소화/최대화 버튼이 비활성화되었습니다.";
            }
        }
        
        static void Main(string[] args)
        {
            MainApp form = new MainApp();

            form.Width = 400;
            form.MouseDown += new MouseEventHandler(form_MouseDown); // MouseDown 이벤트는 마우스 커서가 해당 컨트롤 위에 있을 때 마우스 단추 클릭하면 발생

            Application.Run(form);
        }
    }
}
