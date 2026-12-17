using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

public static class BatchTestRunner
{
    const string OutputPath = "Temp/EditModeTestResults.txt";

    [MenuItem("PasarSpiritual/Run EditMode Tests")]
    public static void RunEditModeTests()
    {
        var api = ScriptableObject.CreateInstance<TestRunnerApi>();
        var collector = new ResultCollector(api);
        api.RegisterCallbacks(collector);
        api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode }));
    }

    sealed class ResultCollector : ICallbacks
    {
        readonly TestRunnerApi api;
        readonly StringBuilder sb = new StringBuilder();
        int passed, failed, skipped;

        public ResultCollector(TestRunnerApi api) { this.api = api; }

        public void RunStarted(ITestAdaptor testsToRun)
        {
            sb.Clear();
            passed = failed = skipped = 0;
        }

        public void TestStarted(ITestAdaptor test) { }

        public void TestFinished(ITestResultAdaptor result)
        {
            if (result.HasChildren) return;
            if (result.TestStatus == TestStatus.Passed) passed++;
            else if (result.TestStatus == TestStatus.Failed)
            {
                failed++;
                sb.AppendLine($"FAIL: {result.FullName}\n  {result.Message}");
            }
            else skipped++;
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            string summary = $"EditMode Tests: Total={passed + failed + skipped} Passed={passed} Failed={failed} Skipped={skipped}";
            sb.Insert(0, summary + "\n");
            Directory.CreateDirectory("Temp");
            File.WriteAllText(OutputPath, sb.ToString());
            Debug.Log("[BatchTestRunner] " + summary);
            api.UnregisterCallbacks(this);
            Object.DestroyImmediate(api);
        }
    }
}
