using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;

namespace Server
{
    public partial class Form1 : Form
    {
        private delegate void srvDelegate(object temp, int loc);

        private TcpListener listener;
        private Socket connection;
        NetworkStream connectionStream = null;

        //Wait For Connection thread
        //Manages incoming connections
        private Thread WFCThread = null;
        private static BinaryFormatter formatter = new BinaryFormatter();
        Thread[] AllThreads;
        CData[] AllSockets;
        int NextLocation = 0;

        public Form1()
        {
            InitializeComponent();
            AllThreads = new Thread[5]; //creates array
            AllSockets = new CData[5]; //creates array
        }

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            //WFCThread == null
            //If the thread has never been created
            //OR
            //If the thread is dead
            //IsAlive is a proprty that tells us if
            if (WFCThread == null || !WFCThread.IsAlive)
            {
                //Is this a parameterized thread? No
                WFCThread = new Thread(new ThreadStart(WFCProcedure));
                WFCThread.Start();
            }
        }

        private void btnStopServer_Click(object sender, EventArgs e)
        {
            if (WFCThread != null && WFCThread.IsAlive)
            {
                listener.Stop(); //stops the blocking call listener.AcceptSocket()
                NextLocation = 0;
            }

            for (int x = 0; x < 5; x++)
            {
                if (AllSockets[x] != null && AllThreads[x] != null && AllThreads[x].IsAlive)
                {
                    AllSockets[x].TheSocket.Close();
                    AllThreads[x].Join();
                    AllThreads[x] = null;
                    AllSockets[x] = null;
                }
            }
        }

        private void WFCProcedure()
        {
            int port = 3005;
            IPAddress localAddr = IPAddress.Parse("127.0.0.1");

            listener = new TcpListener(localAddr, port);
            listener.Start();

            try
            {
                while (NextLocation < 5)
                {
                    connection = listener.AcceptSocket(); //blocking call
                    MessageBox.Show("Connection Made");

                    AllSockets[NextLocation] = new CData();

                    //If we want to shut this down, we need the socket
                    AllSockets[NextLocation].TheSocket = connection;

                    //This is the stream (Think of it like a pointer to the client)
                    AllSockets[NextLocation].ConnStream = new NetworkStream(connection);
                    AllSockets[NextLocation].Connected = true;

                    //Can be used to track which client connection this is. 
                    //Might not need this, but we have it for debugging
                    AllSockets[NextLocation].which = NextLocation;

                    AllThreads[NextLocation] = new Thread(new ParameterizedThreadStart(AreYouTalkingToME));
                    AllThreads[NextLocation] = new Thread(new ParameterizedThreadStart(ActionRequests));
                    AllThreads[NextLocation].Start(AllSockets[NextLocation]);
                    NextLocation++;
                }
            }
            catch (SocketException)
            {
                MessageBox.Show("Server Shutting down!");
            }
        }

        private void ActionRequests(object obj)
        {
            CData who = null;
            object temp;
            if (obj is CData)
            {
                who = (CData)obj;
            }

            try
            {
                while (true)
                {
                    if (who != null)
                    {
                        temp = formatter.Deserialize(who.ConnStream);  //Blocking Call

                        if (listBox1.InvokeRequired)
                        {
                            BeginInvoke(new srvDelegate(SendToListbox), temp, who.which);
                        }
                        for (int x = 0; x < 5; x++)
                        {
                            if (AllSockets[x] != null)
                            {
                                    
                                    formatter.Serialize(AllSockets[x].ConnStream, temp); //send new message to clients
                            }
                        }

                    }
                }
            }
            catch (System.IO.IOException)
            {
                MessageBox.Show("Client Died!");
            }
        }
        private void AreYouTalkingToME(object obj)
        {
            CData who = null;
            object temp;
            if (obj is CData)
            {
                who = (CData)obj;
            }

            try
            {
                while (true)
                {
                    if (who != null)
                    {
                        temp = formatter.Deserialize(who.ConnStream);  //Blocking Call

                        if (listBox1.InvokeRequired)
                        {
                            BeginInvoke(new srvDelegate(SendToListbox), temp, who.which);
                        }
                        for (int x = 0; x < 5; x++)
                        {
                            if (AllSockets[x] != null)
                            {
                                if (AllSockets[x].which != who.which)
                                    
                                    formatter.Serialize(AllSockets[x].ConnStream, temp); //send new message to clients
                            }
                        }

                    }
                }
            }
            catch (System.IO.IOException)
            {
                MessageBox.Show("Client Died!");
            }
        }
        private void SendToListbox(object obj, int location)
        {
            if (obj is Packet.Message)
            {
                Packet.Message m = (Packet.Message)obj;
                listBox1.Items.Add(location.ToString() + " " + m.message);
            }
            else if (obj is Packet.Question)
            {
                Packet.Question q = (Packet.Question)obj;
                listBox1.Items.Add(location.ToString() + " " + q.Operand1.ToString() + q.Operator + q.Operand2.ToString());
            }
            else if (obj is Packet.HitRequest)
            {
                Packet.HitRequest h = (Packet.HitRequest)obj;
                listBox1.Items.Add(location.ToString() + " " + h.hitRequest); 
            }
            else if (obj is string)
            {
                listBox1.Items.Add(location.ToString() + " " + (string)obj);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
