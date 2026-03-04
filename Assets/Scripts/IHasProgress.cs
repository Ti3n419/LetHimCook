using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHasProgress
{
    public event EventHandler<OnProgressChangeEventArgs> OnProgressChanged;// su kien khi tien do thay doi
    public class OnProgressChangeEventArgs : EventArgs// lop chua du lieu su kien
    {
        public float progressNormalized;// tien do 
    }
}
