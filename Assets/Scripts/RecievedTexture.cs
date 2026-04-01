using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;


public class RecievedTexture : MonoBehaviour
{

    private ushort width;
    private ushort height;
    private double pixel_spacing;
    private byte[] texturedata;
    private ushort center_x;
    private ushort center_y;

    public RecievedTexture()
    {
        width = 0;
        height = 0;
        pixel_spacing = 0.01;
        texturedata = new byte[1];
    }

    public RecievedTexture(ushort width, ushort height, double pxsp, byte[] textdata)
    {
        this.width = width;
        this.height = height;
        this.pixel_spacing = pxsp;
        this.texturedata = textdata;
    }

    public ushort getWidth()
    {
        return width;
    }

    public void setWidth(ushort width)
    {
        this.width = width;
    }

    public ushort getHeight()
    {
        return height;
    }

    public void setHeight(ushort height)
    {
        this.height = height;
    }

    public double getPixelSpacing()
    {
        return pixel_spacing;
    }

    public void setPixelSpacing(double pixel_spacing)
    {
        this.pixel_spacing = pixel_spacing;
    }

    public byte[] getBytes()
    {
        return texturedata;
    }

    public void setBytes(byte[] bytes)
    {
        this.texturedata = bytes;
    }

    public ushort getPosX()
    {
        return center_x;
    }

    public void setPosX(ushort pos_x)
    {
        this.center_x = pos_x;
    }

    public ushort getPosY()
    {
        return center_y;
    }

    public void setPosY(ushort pos_y)
    {
        this.center_y = pos_y;
    }
}
