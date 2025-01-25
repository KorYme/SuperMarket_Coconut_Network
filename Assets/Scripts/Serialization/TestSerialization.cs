using System.Collections.Generic;
using UnityEngine;

public class TestSerialization : MonoBehaviour
{
    void Start()
    {
        List<byte> bytes = new List<byte>();
        CoconUtils.SerializeString(bytes, "Value");
        CoconUtils.SerializeU16(bytes, 15);
        CoconUtils.SerializeColor(bytes, Color.red);

        int offset = 0;
        Debug.Log(CoconUtils.DeserializeString(bytes, ref offset));
        Debug.Log(CoconUtils.DeserializeU16(bytes, ref offset));
        Debug.Log(CoconUtils.DeserializeColor(bytes, ref offset));
    }
}
