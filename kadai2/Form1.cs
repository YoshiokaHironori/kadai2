using System;
using System.Drawing; // Colorクラスを使うために必要
using System.Windows.Forms;

namespace kadai2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 入力ボックスに入力があるかどうか確認
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                // 入力されていない場合
                label1.Text = "からっぽ";
                label1.ForeColor = Color.Yellow; // 黄色の文字
            }
            else
            {
                // 入力がある場合：入力内容チェック用のメソッドを呼び出し
                CheckInputContent(textBox1.Text);
            }
        }

        // 入力内容チェック用のメソッド
        private void CheckInputContent(string input)
        {
            bool hasYama = input.Contains("山");
            bool hasUmi = input.Contains("海");

            if (hasYama && hasUmi)
            {
                // 「山」も「海」も含まれている場合
                label1.Text = "どちらも含まれている";
                label1.ForeColor = Color.Red; // 赤色の文字
            }
            else if (hasYama)
            {
                // 「山」が含まれている場合
                label1.Text = "山が含まれている";
                label1.ForeColor = Color.Green; // 緑色の文字
            }
            else if (hasUmi)
            {
                // 「海」が含まれている場合
                label1.Text = "海が含まれている";
                label1.ForeColor = Color.Blue; // 青色の文字
            }
            else
            {
                // どちらも含まれていない場合
                label1.Text = "どちらも含まれてない";
                label1.ForeColor = Color.Black; // 黒色の文字
            }
        }
    }
}