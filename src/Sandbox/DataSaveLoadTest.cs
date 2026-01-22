using Vivyd.Assets.AssetLoaders;
using Vivyd.Assets.AssetSerializers;

namespace Sandbox;

#pragma warning disable CS0414
#pragma warning disable CS8618
public static class DataSaveLoadTest
{
    class TestClass
    {
        //int IntegerFieldPrivate = 1;
        //int IntegerPropertyPrivate { get; set; } = 2;

        public int IntegerFieldPublic;
        public int IntegerPropertyPublic { get; set; }

        public float FloatField;
        public string StringField;
        public float[] FloatArray;
        public IEnumerable<float> FloatEnumerable;
        public List<float> FloatList;
        public string[] StringArray;
    }

    record TestRecord
    {
        public int IntegerField;
        public float[] FloatArray;
        public string[] StringArray;
    }

    public static void Run()
    {
        TestClass test = new()
        {
            IntegerFieldPublic = 3,
            IntegerPropertyPublic = 4,
            FloatField = 5.1f,
            StringField = "test1",
            FloatArray = new[] { 6f, 7f, 8f },
            FloatEnumerable = new List<float> { 9, 10, 11 },
            FloatList = new List<float> { 12, 13, 14 },
            StringArray = new[] { "test2", "test3", "test4" }
        };

        TestRecord testRec = new()
        {
            IntegerField = 5,
            FloatArray = new[] { 1f, 2f },
            StringArray = new[] { "jaj", "jajja" }
        };

        DataFileSerializer serializer = new();
        DataFileLoader loader = new();

        serializer.Save("Assets/test.yaml", test);
        TestClass testDeserialized = loader.Load<TestClass>("Assets/test.yaml");

        serializer.Save("Assets/testRec.yaml", testRec);
        TestRecord testRecDeserialized = loader.Load<TestRecord>("Assets/testRec.yaml");
    }
}