
public class Recorder
{
//    private Dictionary<VectorI3, Holder> _recorded;
//    private int xmax = 0, xmin = int.MaxValue, ymax = 0, ymin = int.MaxValue, zmax = 0, zmin = int.MaxValue;


//    private VectorI3 _origin;
//    private readonly int _distanceMax;
//    private readonly byte[] _allowedTypes;
//    private ToolInterface Interface;

//    private Stack<VectorI3> _stack = new Stack<VectorI3>();

//    private class Holder
//    {
//        public int count = 0;
//        public byte bType;
//        public byte rot;
//        public byte tex;
//    }

//    /*public Recorder(VectorI3 origin, byte[] allowedTypes)
//    {
//        _origin = origin;
	
//        _allowedTypes = allowedTypes;

//        _recorded = new Dictionary<VectorI3, Holder>();
//    }*/

//    public Recorder(ToolInterface t, VectorI3 origin)
//    {
//        Interface = t;
//        _origin = origin;
//        _recorded = new Dictionary<VectorI3, Holder>();
//    }


//    public ObjectDatas Record(byte texture,bool allTypesMode)
//    {
//        _stack.Push(_origin);

//        while (_stack.Count > 0)
//        {
//            VectorI3 v = _stack.Pop();
//            Holder record = BlockAt(v);
			
//            if (record != null && (allTypesMode || record.tex == texture))
//            {
//                if (_recorded.ContainsKey(v))
//                {
//                    _recorded[v].count++;
//                }
//                else
//                {
//                    _recorded.Add(v, record);
//                }

//                if (_recorded[v].count > 32) continue;

//                _stack.Push(v + Vector3.up);
//                _stack.Push(v + Vector3.back);
//                _stack.Push(v + Vector3.left);
//                _stack.Push(v - Vector3.back);
//                _stack.Push(v - Vector3.left);
//                _stack.Push(v - Vector3.up);
//            }
//        }

//        /*5.     Set n equal to the last element of Q.
//7.     Remove last element from Q.
//8.     If the color of n is equal to target-color:
//9.         Set the color of n to replacement-color.
//10.        Add west node to end of Q.
//11.        Add east node to end of Q.
//12.        Add north node to end of Q.
//13.        Add south node to end of Q.
//        */


//        if (_recorded.Count == 0) return null;

//        foreach (VectorI3 v in _recorded.Keys)
//        {
//            if (v.x < xmin) xmin = v.x;
//            if (v.y < ymin) ymin = v.y;
//            if (v.z < zmin) zmin = v.z;

//            if (v.x > xmax) xmax = v.x;
//            if (v.y > ymax) ymax = v.y;
//            if (v.z > zmax) zmax = v.z;
//        }

//        ObjectDatas data = new ObjectDatas();
//        data.SizeX = 1 + xmax - xmin;
//        data.SizeY = 1 + ymax - ymin;
//        data.SizeZ = 1 + zmax - zmin;
//        data.InitArrays();

//        foreach (VectorI3 v in _recorded.Keys)
//        {
//            int x = v.x - xmin;
//            int y = v.y - ymin;
//            int z = v.z - zmin;

//            data.Types[x, y, z] = _recorded[v].bType;
//            data.Textures[x, y, z] = _recorded[v].tex;
//            data.Rotations[x, y, z] = _recorded[v].rot;
//        }

//        return data;
//    }

//    private Holder BlockAt(VectorI3 v)
//    {
//        ObjectChunk chunk = Interface.Manager.GetChunkFromWorldPosition(v);
//        //Debug.Log("****" + v + " " + chunk);

//        if (chunk == null) return null; //out of world

//        byte currentType = 0;
//        byte currentTex = 0;
//        byte currentRot = 0;

//        int x = (int) v.x%ObjectChunk.ChunkSizeX;
//        int y = (int) v.y%ObjectChunk.ChunkSizeY;
//        int z = (int) v.z%ObjectChunk.ChunkSizeZ;

//        chunk.GetValues(x, y, z, ref currentType, ref currentTex, ref currentRot);

//        if (currentTex == 0) return null;

//        Holder h = new Holder();
//        h.bType = currentType;
//        h.rot = currentRot;
//        h.tex = currentTex;

//        return h;
//    }
}