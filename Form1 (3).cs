using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        Stack stack = new Stack();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstStack_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstStack_DrawItem(object sender, DrawItemEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtOutput_TextChanged(object sender, EventArgs e)
        {

        }

        //Icon paste
        private void buttonpaste_Click(object sender, EventArgs e)
        {
            if (!stack.IsEmpty())
            {
                textOutput.Text = stack.Pop();

                if (listStack.Items.Count > 0)
                    listStack.Items.RemoveAt(listStack.Items.Count - 1);
            }
        }

        //Icon copy
        private void buttoncopy_Click(object sender, EventArgs e)
        {
            if (textInput.Text != "")
            {
                stack.Push(textInput.Text);
                listStack.Items.Add(textInput.Text);
                textInput.Text = "";
            }
        }

        //Icon Clear
        private void buttonclear_Click(object sender, EventArgs e)
        {
            listStack.Items.Clear();
            textOutput.Text = "";
        }
    }

    class Stack
    {
        class Node
        {
            public string data;
            public Node next;

            public Node(string x)
            {
                data = x;//lưu giá trị 
            }
        }

        Node top; //đỉnh
        int count = 0;//đếm phần tử

        public void Push(string x)
        {
            top = new Node(x) { next = top };//tạo node mới gtri x, node mới hơn sẽ làm top
            count++;// tăng số phần tử
        }

        public string Pop()
        {
            if (top == null) 
                return "";  // top rỗng thì trả về ""

            string x = top.data; // lấy gtri ở top
            top = top.next;// gtri tiếp theo sẽ thành top
            count--;// giảm phần tử 
            return x;
        }

        public int Size()
        {
            return count;// trả về phần tử sau khi thay top
        }

        public bool IsEmpty()
        {
            return count == 0;//không có phần tử thì trả về 0
        }

        public string Peek()
        {
            if (IsEmpty())
                return "";
            return top.data;
        }
    }
}
