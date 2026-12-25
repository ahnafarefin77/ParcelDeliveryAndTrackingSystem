using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace ParcelDeliveryAndTrackingSystem
{
    public static class CodeViewer
    {
        public static void Attach(Button button, string formName, string methodName)
        {
            if (button == null) return;

            button.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Right) Show(button.Text, formName, methodName);
            };
        }

        public static void AttachInput(Control input, string title, string formName, params string[] methodNames)
        {
            if (input == null) return;

            input.ContextMenuStrip = new ContextMenuStrip();
            input.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Right) Show(title, formName, methodNames);
            };
        }

        private static void Show(string buttonText, string formName, params string[] methodNames)
        {
            string code = "";
            foreach (string name in methodNames)
                code += ReadMethod(formName, name) + Environment.NewLine;

            Form window = new Form
            {
                Text = buttonText + "  -  " + formName + ".cs",
                Size = new Size(900, 560),
                StartPosition = FormStartPosition.CenterScreen
            };

            window.Controls.Add(new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                BackColor = Color.White,
                Text = code,
                TabStop = false
            });

            window.ShowDialog();
            window.Dispose();
        }

        private static string ReadMethod(string formName, string methodName)
        {
            Stream stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("Source." + formName + ".cs");
            if (stream == null) return "Source file not found.";

            using (StreamReader reader = new StreamReader(stream))
            {
                StringBuilder code = new StringBuilder();
                int depth = 0;
                bool found = false, opened = false;
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string start = line.TrimStart();
                    bool declaration = start.StartsWith("private ") || start.StartsWith("public ");
                    if (!found && declaration && line.Contains(" " + methodName + "(")) found = true;
                    if (!found) continue;

                    code.AppendLine(line.StartsWith("        ") ? line.Substring(8) : line);

                    foreach (char c in line)
                    {
                        if (c == '{') { depth++; opened = true; }
                        if (c == '}') depth--;
                    }
                    if (opened && depth == 0) break;
                }

                return found ? code.ToString() : "Method not found.";
            }
        }
    }
}
