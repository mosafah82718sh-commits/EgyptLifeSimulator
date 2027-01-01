using UnityEngine;

/// <summary>
/// Procedural blockout for an Egyptian urban street. Replace generated primitives
/// with authored meshes/materials as production art becomes available.
/// </summary>
public sealed class EgyptStreetGenerator : MonoBehaviour
{
    [Header("Street layout")]
    [Min(1)] public int blocksPerSide = 5;
    [Min(8f)] public float blockSpacing = 24f;
    [Min(20f)] public float streetLength = 132f;
    public float roadWidth = 10f;

    private Transform root;
    private Material asphalt, sand, plasterA, plasterB, glass, dark, curb, green, metal, carBlue, carWhite;

    private void Start()
    {
        Build();
    }

    [ContextMenu("Rebuild Egyptian Street")]
    public void Build()
    {
        if (root) Destroy(root.gameObject);
        root = new GameObject("Generated_Egyptian_Street").transform;
        root.SetParent(transform, false);
        asphalt = Mat("Road_Asphalt", new Color(0.105f,0.115f,0.12f));
        sand = Mat("Sidewalk_Stone", new Color(0.56f,0.49f,0.38f));
        plasterA = Mat("Warm_Plaster", new Color(0.72f,0.62f,0.49f));
        plasterB = Mat("Light_Plaster", new Color(0.82f,0.75f,0.63f));
        glass = Mat("Window_Glass", new Color(0.12f,0.22f,0.27f));
        dark = Mat("Shop_Shutter", new Color(0.19f,0.18f,0.16f));
        curb = Mat("Curb_Paint", new Color(0.83f,0.79f,0.68f));
        green = Mat("Palm_Leaves", new Color(0.16f,0.30f,0.14f));
        metal = Mat("Street_Metal", new Color(0.12f,0.13f,0.14f));
        carBlue = Mat("Parked_Car_Blue", new Color(0.07f,0.19f,0.30f));
        carWhite = Mat("Parked_Car_White", new Color(0.78f,0.78f,0.73f));

        Cube("Road", new Vector3(0,-0.08f,0), new Vector3(roadWidth,0.16f,streetLength), asphalt);
        Cube("Left_Sidewalk", new Vector3(-roadWidth*0.5f-2f,0.02f,0), new Vector3(4f,0.24f,streetLength), sand);
        Cube("Right_Sidewalk", new Vector3(roadWidth*0.5f+2f,0.02f,0), new Vector3(4f,0.24f,streetLength), sand);
        for (float z=-streetLength*0.5f+5f; z<streetLength*0.5f; z+=12f)
            Cube("Broken_Centre_Line", new Vector3(0,0.012f,z), new Vector3(0.14f,0.025f,5f), curb);

        for (int i=0;i<blocksPerSide;i++)
        {
            float z=-((blocksPerSide-1)*blockSpacing)*0.5f+i*blockSpacing;
            BuildBuilding(-1,z,i);
            BuildBuilding(1,z,i);
            if (i%2==0)
            {
                BuildPalm(-roadWidth*0.5f-2.9f,z+7f);
                BuildPalm(roadWidth*0.5f+2.9f,z-5f);
            }
            BuildLamp(-roadWidth*0.5f-1.45f,z-7f);
            BuildLamp(roadWidth*0.5f+1.45f,z+7f);
            if (i%2==1)
            {
                BuildParkedCar(-roadWidth*0.5f-1.2f,z+1f,i%3==0);
                BuildParkedCar(roadWidth*0.5f+1.2f,z-1f,i%3!=0);
            }
        }
    }

    private void BuildBuilding(int side,float z,int index)
    {
        float x=side*(roadWidth*0.5f+8.2f);
        float h=10f+(index%3)*2.5f;
        float w=12f;
        var wall=Cube("Apartment_Block",new Vector3(x,h*0.5f,z),new Vector3(w,h,blockSpacing-2f),index%2==0?plasterA:plasterB);
        wall.transform.SetParent(root,false);
        for(int floor=0;floor<3;floor++)
        {
            float y=2.2f+floor*2.7f;
            for(int bay=-1;bay<=1;bay++)
            {
                float offset=bay*3.4f;
                Cube("Window_Recess",new Vector3(x+offset,y,z-blockSpacing*0.5f+0.75f),new Vector3(1.75f,1.45f,0.12f),dark);
                Cube("Window_Glass",new Vector3(x+offset,y,z-blockSpacing*0.5f+0.66f),new Vector3(1.42f,1.12f,0.08f),glass);
                Cube("Window_Sill",new Vector3(x+offset,y-0.78f,z-blockSpacing*0.5f+0.58f),new Vector3(1.95f,0.12f,0.35f),curb);
            }
        }
        Cube("Shop_Shutter",new Vector3(x,1.35f,z-blockSpacing*0.5f+0.72f),new Vector3(5.2f,2.25f,0.16f),dark);
        Cube("Shop_Sign",new Vector3(x,2.75f,z-blockSpacing*0.5f+0.62f),new Vector3(6f,0.65f,0.18f),Mat("Sign_"+index,new Color(0.16f,0.22f,0.23f)));
        var sign=new GameObject("Arabic_Shop_Sign").AddComponent<TextMesh>();
        sign.text=index%2==0?"بقالة":"مقهى";
        sign.fontSize=72; sign.characterSize=0.055f; sign.anchor=TextAnchor.MiddleCenter; sign.alignment=TextAlignment.Center;
        sign.color=new Color(0.96f,0.88f,0.68f);
        sign.transform.SetParent(root,false);
        sign.transform.position=new Vector3(x,2.75f,z-blockSpacing*0.5f+0.49f);
        sign.transform.rotation=Quaternion.Euler(0,side==1?180:0,0);
    }

    private void BuildPalm(float x,float z)
    {
        Cylinder("Palm_Trunk",new Vector3(x,2.1f,z),0.24f,4.2f,Mat("Palm_Trunk_Mat",new Color(0.35f,0.25f,0.15f)));
        for(int i=0;i<7;i++)
        {
            float a=i*Mathf.PI*2f/7f;
            var leaf=Cube("Palm_Frond",new Vector3(x+Mathf.Cos(a)*1.05f,4.1f,z+Mathf.Sin(a)*1.05f),new Vector3(0.18f,0.12f,2.5f),green);
            leaf.transform.rotation=Quaternion.Euler(0, -a*Mathf.Rad2Deg, 25f);
        }
    }

    private void BuildLamp(float x,float z)
    {
        Cylinder("Street_Lamp_Pole",new Vector3(x,2.5f,z),0.07f,5f,metal);
        Cube("Street_Lamp_Arm",new Vector3(x+(x<0?0.65f:-0.65f),4.85f,z),new Vector3(1.35f,0.09f,0.09f),metal);
        var bulb=Cube("Street_Lamp",new Vector3(x+(x<0?1.2f:-1.2f),4.78f,z),new Vector3(0.35f,0.18f,0.35f),curb);
        bulb.GetComponent<Renderer>().material.EnableKeyword("_EMISSION");
        bulb.GetComponent<Renderer>().material.SetColor("_EmissionColor",new Color(0.5f,0.38f,0.18f));
    }

    private void BuildParkedCar(float x,float z,bool blue)
    {
        var body=Cube("Parked_Sedan_Body",new Vector3(x,0.75f,z),new Vector3(1.75f,0.85f,4f),blue?carBlue:carWhite);
        Cube("Parked_Sedan_Cabin",new Vector3(x,1.35f,z-0.1f),new Vector3(1.48f,0.62f,1.9f),glass).transform.SetParent(body.transform.parent,false);
        for(int side=-1;side<=1;side+=2)
            for(int axle=-1;axle<=1;axle+=2)
                Cylinder("Parked_Car_Wheel",new Vector3(x+side*0.9f,0.38f,z+axle*1.25f),0.34f,0.18f,dark,90f);
    }

    private GameObject Cube(string name,Vector3 pos,Vector3 scale,Material mat)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.SetParent(root,false);
        go.transform.localPosition=pos; go.transform.localScale=scale; go.GetComponent<Renderer>().sharedMaterial=mat; return go;
    }
    private void Cylinder(string name,Vector3 pos,float radius,float height,Material mat,float rotation=0f)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder); go.name=name; go.transform.SetParent(root,false);
        go.transform.localPosition=pos; go.transform.localScale=new Vector3(radius*2f,height*0.5f,radius*2f);
        go.transform.localRotation=Quaternion.Euler(0,0,rotation); go.GetComponent<Renderer>().sharedMaterial=mat;
    }
    private Material Mat(string name,Color color)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null) shader=Shader.Find("Standard");
        var m=new Material(shader); m.name=name; m.color=color; return m;
    }
}
