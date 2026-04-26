using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EvidenceObject
{
    [Header("--------- Object Information ---------")]
    public string object_Name;
    public string object_Description;
    public Sprite object_Image;

    public EvidenceObject(string object_Name, string object_Description, Sprite object_Image)
    {
        this.object_Name = object_Name;
        this.object_Description = object_Description;
        this.object_Image = object_Image;
    }
}
