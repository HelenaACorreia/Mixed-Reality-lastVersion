using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ImageStamp
{
    private byte[] data;
    private long ticks;

    public ImageStamp(byte[] data, long ticks)
    {
        this.data = data;
        this.ticks = ticks;
    }

    public byte[] getdata()
    {
        return data;
    }

    public long getticks()
    {
        return ticks;
    }
}
