using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using UnityEngine;

public class DataReciever : MonoBehaviour
{

    private Socket Socket;
    private int PacketSize;
    private byte[] Texture;
    private int Size;
    private string State;
    private long PacketsComplete;
    private long PacketsFailed;
    private double TimeTook;
    private double TimeBetweenFrames;
    private readonly object TextureLock = new object();
    private ushort Width;
    private ushort Height;
    private RecievedTexture RText;

    public bool saveframe;
    public List<ImageStamp> frames;

    public bool perf_flag;
    public double avg_sum;
    public long times;
    public long success;
    public long failed;

    public int connectionPort = 25001;
    TcpListener server;
    TcpClient client;
    bool running;

    public DataReciever()
    {
        PacketSize = 512;
        Texture = null;
        TimeTook = 0;
        Size = 0;
        PacketsComplete = PacketsFailed = 0;
        State = "";
        Width = 0;
        Height = 0;
        RText = new RecievedTexture();

        saveframe = false;
        frames = new List<ImageStamp>(2000);

        perf_flag = false;
        avg_sum = 0;
        times = 0;
        success = 0;
        failed = 0;
    }
    public long GetCompleted()
    {
        return PacketsComplete;
    }

    public string GetState()
    {
        return State;
    }

    public long GetFailed()
    {
        return PacketsFailed;
    }

    private void SetRecTexture(ushort w, ushort h, double pixelspacing, byte[] data, ushort pos_x, ushort pos_y)
    {
        lock (TextureLock)
        {
            RText.setWidth(w);
            RText.setHeight(h);
            RText.setPixelSpacing(pixelspacing);
            RText.setBytes(data);
            RText.setPosX(pos_x);
            RText.setPosY(pos_y);
        }
    }

    private void SaveFrame(byte[] data, long timestamp)
    {
        frames.Add(new ImageStamp(data, timestamp));
    }

    public RecievedTexture GetRecTexture()
    {
        lock (TextureLock)
        {
            return RText;
        }
    }

    public void Run()
    {

        server = new TcpListener(IPAddress.Any, connectionPort);
        server.Start();

        client = server.AcceptTcpClient();

        running = true;
        while (running)
        {
            NetworkStream nwStream = client.GetStream();
            byte[] buffer = new byte[client.ReceiveBufferSize];
            int bytesRead = nwStream.Read(buffer, 0, client.ReceiveBufferSize);

            // Decode the bytes into a string
            string dataReceived = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            // Make sure we're not getting an empty string
            //dataReceived.Trim();
            if (dataReceived != null && dataReceived != "")
            {
                // Convert the received string of data to the format we are using
                UnityEngine.Debug.LogError("Recieved" + dataReceived);
            }
        }
        server.Stop();

 



        /*Stopwatch stopwatch = Stopwatch.StartNew();

        Socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        Socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.ReuseAddress, true);
        Socket.Bind(new IPEndPoint(IPAddress.Any, 4444));

        int last_packet = 0;
        long current_frame_id = 0;
        List<byte> current_frame_data = new List<byte>(250000);

        ushort height = 0, width = 0, posX = 0, posY = 0;
        double pixel_spacing = 0;

        while (true)
        {
            byte[] rcv_buffer = new byte[PacketSize];
            try
            {
                if (Socket.Receive(rcv_buffer, 0, PacketSize, SocketFlags.None) == PacketSize)
                {
                    List<byte> buf_rcv = new List<byte>(rcv_buffer);
                    ushort packet_num = BitConverter.ToUInt16(buf_rcv.GetRange(0, 2).ToArray());
                    long frame_id = BitConverter.ToInt64(buf_rcv.GetRange(2, 8).ToArray());

                    if (packet_num > 0)
                    {

                        ushort packet_bytes = BitConverter.ToUInt16(buf_rcv.GetRange(10, 2).ToArray());

                        bool lastpflag = false;
                        byte lastp = buf_rcv[12];
                        if (lastp == 1)
                        {
                            lastpflag = true;
                        }

                        List<byte> usable_data = buf_rcv.GetRange(13, packet_bytes);

                        if (last_packet + 1 == packet_num && current_frame_id == frame_id) //middle packet
                        {
                            current_frame_data.AddRange(usable_data);
                            last_packet++;
                            Size += packet_bytes;

                            if (lastpflag)
                            {
                                State = "F";
                                PacketsComplete++;

                                SetRecTexture(width, height, pixel_spacing, current_frame_data.ToArray(), posX, posY);
                                if (saveframe)
                                {
                                    SaveFrame(current_frame_data.ToArray(), DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                                }

                                last_packet = -1;
                                current_frame_id = -1;

                                Size = RText.getBytes().Length;

                                if (perf_flag)
                                {
                                    avg_sum += stopwatch.Elapsed.TotalMilliseconds;
                                    times++;
                                    success++;
                                }
                            }

                            State = "M";
                        }
                        else if (last_packet + 1 != packet_num || current_frame_id != frame_id) //lost packet
                        {
                            State = "L";
                            PacketsFailed++;
                            current_frame_data.Clear();
                            last_packet = -1;
                            current_frame_id = -1;

                            Size = 0;

                            if (perf_flag)
                            {
                                failed++;
                            }
                        }
                        else //unhandled
                        {
                            State = "U";
                            current_frame_data.Clear();
                            last_packet = -1;
                            current_frame_id = -1;

                            Size = 0;

                            if (perf_flag)
                            {
                                failed++;
                            }
                        }
                    }
                    else if (packet_num == 0)
                    {
                        width = BitConverter.ToUInt16(buf_rcv.GetRange(10, 2).ToArray());
                        height = BitConverter.ToUInt16(buf_rcv.GetRange(12, 2).ToArray());
                        pixel_spacing = BitConverter.ToDouble(buf_rcv.GetRange(14, 8).ToArray());
                        posX = BitConverter.ToUInt16(buf_rcv.GetRange(22, 2).ToArray());
                        posY = BitConverter.ToUInt16(buf_rcv.GetRange(24, 2).ToArray());

                        last_packet = 0;
                        current_frame_id = frame_id;

                        Size = 0;

                        current_frame_data.Clear();

                        if (perf_flag)
                        {
                            stopwatch = Stopwatch.StartNew();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                string amburger = e.Message;
                UnityEngine.Debug.Log(amburger);
            }
        }*/
    }
}
