using System;
using DotLiquid;
using Tyrannoport.Trx.Models;

namespace Tyrannoport.Models
{
    internal class Test : Drop
    {
        private readonly UnitTest _test;
        private readonly UnitTestResult _result;

        static Test()
        {
            Template.RegisterSafeType(typeof(TestOutcome), o => o.ToString());
        }

        public Test(UnitTest test, UnitTestResult unitTestResult)
        {
            _test = test;
            _result = unitTestResult;
            if (_result.Output?.ErrorInfo != null)
            {
                Error = new TestError(_result.Output.ErrorInfo);
            }
        }

        public string Slug => _test.Id;

        public string Name => _test.Name;

        public string MethodName => _test.TestMethod.Name;

        public string ClassName => _test.TestMethod.ClassName;

        public string ComputerName => _result.ComputerName;

        public DateTimeOffset Start => DateTimeOffset.Parse(_result.StartTime);

        public DateTimeOffset End => DateTimeOffset.Parse(_result.EndTime);

        public string TestType => _result.TestType;

        public string Adapter => _test.TestMethod.AdapterTypeName;

        public string CodeBase => _test.TestMethod.CodeBase;

        // Null when the result carries no duration, as skipped tests often don't.
        public TimeSpan? Duration =>
            TimeSpan.TryParse(_result.Duration, out var duration) ? duration : null;

        public TestOutcome Outcome => Enum.TryParse<TestOutcome>(_result.Outcome, out var o) ? o : TestOutcome.Other;

        public string? Output => _result.Output?.StdOut;

        public TestError? Error { get; }
    }
}