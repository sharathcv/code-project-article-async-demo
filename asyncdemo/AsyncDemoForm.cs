using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace asyncdemo
{
    public partial class AsyncDemoForm : Form
    {
        public AsyncDemoForm()
        {
            InitializeComponent();
        }

        ////////////////////// async void example ////////////////////////
        // You can see that WriteRandomLine() and WriteLine() calls return immediately on 
        // hitting await inside those function calls. Since WriteRandomLine() and WriteLine() 
        // are async void functions, await cannot be applied on that. Once the control is returned
        // back to CallAsyncVoidButton_Click() function, execution continues in that function. Due
        // to this reason, you can see the separator ("------------") and the text "ASYNC VOID BUTTON CLICK FINISHED"
        // getting printed before the await in WriteRandomLine() and WriteLine() returns.
        private void CallAsyncVoidButton_Click(object sender, EventArgs e)
        {
            DisableAllButtons();
            try
            {
                richTextBox.LoadFile("../../asyncvoid.rtf");
            }
            catch (Exception ex)
            {
                richTextBox.Text = "Unable to list code. Reason: " + ex.Message;
            }

            // clear the list before writing
            listBox.Items.Clear();
            listBox.Items.Add(string.Format("Current Thread Id: {0}", Thread.CurrentThread.ManagedThreadId));
            for (int i = 0; i < 10; i++)
            {
                WriteRandomLine();
                WriteLine();
                listBox.Items.Add("------------");
            }
            listBox.Items.Add("ASYNC VOID BUTTON CLICK FINISHED");
            EnableAllButtons();
        }

        private async void WriteRandomLine()
        {
            Random rand = new Random();
            int rand_num = rand.Next(1200, 2000);
            // If the value in rand_num is less than 1500, then "Random Line" gets printed
            // otherwise "Non-Random Line" gets printed
            await Task.Delay(rand_num);
            listBox.Items.Add(string.Format("Random Line - delay = {0}ms, Thread Id = {1}", rand_num, Thread.CurrentThread.ManagedThreadId));
        }


        private async void WriteLine()
        {
            await Task.Delay(1500);
            listBox.Items.Add("Non-Random Line - delay = 1500ms, Thread Id = " + Thread.CurrentThread.ManagedThreadId);
        }
        ////////////////////// end of async void example //////////////////////

        ////////////////////// async Task example //////////////////////
        // When await is hit inside WriteRandomLineAsync(), control returns to the for loop, here 
        // WriteRandomLineAsync() has await applied to it and hence the control is given to the caller of CallAsyncTaskButton_Click(). 
        // In this version, WriteRandomLineAsync() returns a Task. Once WriteRandomLineAsync() is finished, WriteLineAsync() gets called. 
        // Here also, the flow is similar to WriteRandomLineAsync() since await-s are applied in the same way.
        // Here the results are printed in listbox in the order of call, but at the same time, UI is responsive.
        // Click on the Sychronous Call button to find out the difference, in that case UI would not be responsive till
        // all function calls are completed.
        private async void CallAsyncTaskButton_Click(object sender, EventArgs e)
        {
            DisableAllButtons();
            try
            {
                richTextBox.LoadFile("../../asyncTask.rtf");
            }
            catch (Exception ex)
            {
                richTextBox.Text = "Unable to list code. Reason: " + ex.Message;
            }

            // clear the list before writing
            listBox.Items.Clear();
            listBox.Items.Add(string.Format("Current Thread Id: {0}", Thread.CurrentThread.ManagedThreadId));
            for (int i = 0; i < 10; i++)
            {
                // comment the await in below two lines and it would behave the same way as 
                // when async void button Click() gets called
                await WriteRandomLineAsync();
                await WriteLineAsync();
                listBox.Items.Add("------------");
            }
            listBox.Items.Add("ASYNC BUTTON CLICK FINISHED");
            EnableAllButtons();
        }

        private async Task WriteRandomLineAsync()
        {
            Random rand = new Random();
            int rand_num = rand.Next(1200, 2000);
            // If the value in rand_num is less than 1500, then "Random Line" gets printed
            // otherwise "Non-Random Line" gets printed
            await Task.Delay(rand_num);
            listBox.Items.Add(string.Format("Random Line - delay = {0}ms, Thread Id = {1}", rand_num, Thread.CurrentThread.ManagedThreadId));
        }

        private async Task WriteLineAsync()
        {
            await Task.Delay(1500);
            listBox.Items.Add("Non-Random Line - delay = 1500ms, Thread Id = " + Thread.CurrentThread.ManagedThreadId);
        }
        ////////////////////// end of async Task example //////////////////////

        ////////////////////// normal synchronous call example //////////////////////
        // This has just been added as a demo purpose to show that when this time consuming synchronous 
        // operation is executed, UI goes into non-responding mode and there is no intermediate update 
        // to the UI.
        private void SynchronousCallButton_Click(object sender, EventArgs e)
        {
            DisableAllButtons();
            try
            {
                richTextBox.LoadFile("../../SynchronousCall.rtf");
            }
            catch (Exception ex)
            {
                richTextBox.Text = "Unable to list code. Reason: " + ex.Message;
            }

            // clear the list before writing
            listBox.Items.Clear();
            for (int i = 0; i < 10; i++)
            {
                SynchronousWait10ms();
                SynchronousWait20ms();
                listBox.Items.Add("------------");
            }
            EnableAllButtons();
        }

        private void SynchronousWait10ms()
        {
            Thread.Sleep(200);
            listBox.Items.Add("Wait 10 ms, Thread Id = " + Thread.CurrentThread.ManagedThreadId);
        }

        private void SynchronousWait20ms()
        {
            Thread.Sleep(300);
            listBox.Items.Add("Wait 20 ms, Thread Id = " + Thread.CurrentThread.ManagedThreadId);
        }
        ////////////////////// end of normal synchronous call example //////////////////////

        ////////////////////// Task.Start example //////////////////////
        // This is a regular approach where each of the Task gets called on a separate thread
        // from the ThreadPool
        private void TaskStartButton_Click(object sender, EventArgs e)
        {
            DisableAllButtons();
            try
            {
                richTextBox.LoadFile("../../TaskStart.rtf");
            }
            catch(Exception ex)
            {
                richTextBox.Text = "Unable to list code. Reason: " + ex.Message;
            }

            // clear the list before writing
            listBox.Items.Clear();
            Task demoTask = new Task(DemoTask);
            demoTask.Start();
            EnableAllButtons();
        }

        private void DemoTask()
        {
            try
            {
                List<Task> tsk1 = new List<Task>();
                List<Task> tsk2 = new List<Task>();

                for (int i = 0; i < 10; i++)
                {
                    tsk1.Add(new Task(TaskDemoWait100ms));
                    tsk2.Add(new Task(TaskDemoWaitWait200ms));
                }

                for (int i = 0; i < 10; i++)
                {
                    tsk1[i].Start();
                    tsk2[i].Start();
                    tsk2[i].Wait();
                    listBox.BeginInvoke(new separatorDelegate(() =>
                    { listBox.Items.Add("------------"); }));
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }
        }

        delegate void taskdelegate(int threadId);
        delegate void separatorDelegate();

        private void TaskDemoWait100ms()
        {
            Thread.Sleep(100);
            object[] param = new object[1];

            param[0] = (object)Thread.CurrentThread.ManagedThreadId;

            listBox.BeginInvoke(new taskdelegate((int threadId) =>
            { listBox.Items.Add("Wait 100 ms, Thread Id = " + threadId); }), param);
        }

        private void TaskDemoWaitWait200ms()
        {
            Thread.Sleep(200);
            object[] param = new object[1];

            param[0] = (object)Thread.CurrentThread.ManagedThreadId;

            listBox.BeginInvoke(new taskdelegate((int threadId) =>
            { listBox.Items.Add("Wait 200 ms, Thread Id = " + threadId); }), param);
        }
        ////////////////////// end of Task.Start example //////////////////////

        private void DisableAllButtons()
        {
            CallAsyncVoidButton.Enabled   = false;
            CallAsyncTaskButton.Enabled   = false;
            SynchronousCallButton.Enabled = false;
            TaskRunButton.Enabled         = false;
        }

        private void EnableAllButtons()
        {
            CallAsyncVoidButton.Enabled   = true;
            CallAsyncTaskButton.Enabled   = true;
            SynchronousCallButton.Enabled = true;
            TaskRunButton.Enabled         = true;
        }
    }
}
