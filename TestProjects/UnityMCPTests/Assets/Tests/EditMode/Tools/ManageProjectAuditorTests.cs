#if UNITY_6000_4_OR_NEWER
using MCPForUnity.Editor.Tools.ProjectAuditor;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace MCPForUnityTests.Editor.Tools
{
    /// <summary>
    /// list_categories and list_areas leave out the report's summary category and the enum's
    /// sentinel values, whose names changed in Unity 6.7 (#80). Names are asserted as strings
    /// so this file compiles on every Unity version.
    /// </summary>
    public class ManageProjectAuditorTests
    {
        private static JObject Call(string action)
            => JObject.Parse(JsonConvert.SerializeObject(
                ManageProjectAuditor.HandleCommand(new JObject { ["action"] = action }).GetAwaiter().GetResult()));

        [Test]
        public void ListCategories_OmitsSummaryCategoryAndSentinel()
        {
            JObject resp = Call("list_categories");
            Assert.IsTrue((bool)resp["success"], resp.ToString());

            string[] categories = resp["data"]["categories"].ToObject<string[]>();
            Assert.That(categories, Has.Member("Code"));
            Assert.That(categories, Has.No.Member("Metadata"));
            Assert.That(categories, Has.No.Member("OptimizationSummary"));
            Assert.That(categories, Has.No.Member("FirstCustomCategory"));
        }

        [Test]
        public void ListAreas_ListsSingleAreaFlagsOnly()
        {
            JObject resp = Call("list_areas");
            Assert.IsTrue((bool)resp["success"], resp.ToString());

            string[] areas = resp["data"]["areas"].ToObject<string[]>();
            Assert.That(areas, Has.Member("CPU"));
            Assert.That(areas, Has.No.Member("None"));
            Assert.That(areas, Has.No.Member("All"));
        }
    }
}
#endif
