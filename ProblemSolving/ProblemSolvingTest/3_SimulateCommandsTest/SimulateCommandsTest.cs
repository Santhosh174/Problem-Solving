namespace SimulateCommandsTest
{
    [TestClass]
    public sealed class SimulateCommandsTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            List<string> InputCommands = new List<string>() {  
                "cd /home",
                "cd user",
                "pwd",
                "cd ..",
                "pwd",
                "cd ./projects/../code",
                "pwd" 
            };

            List<string> ExpectedOutput = new List<string>() {  
                "/home/user/",
                "/home/",
                "/home/code/" 
            };

            List<string> ActualOutput = SimulateCommands.Simulate(InputCommands);
            CollectionAssert.AreEqual(ExpectedOutput, ActualOutput);
        }


        [TestMethod]
        public void TestMethod2()
        {
            List<string> InputCommands = new List<string>() {
                "cd /",
                "cd home",
                "cd ./user//",
                "cd ../..",
                "cd ../..",
                "cd var/log",
                "pwd",
                "cd /etc/./nginx/../ssh",
                "pwd",
                "cd ..",
                "pwd"
            };

            List<string> ExpectedOutput = new List<string>() {
                 "/var/log/",
                "/etc/ssh/",
                "/etc/"
            };

            List<string> ActualOutput = SimulateCommands.Simulate(InputCommands);
            CollectionAssert.AreEqual(ExpectedOutput, ActualOutput);
        }

        [TestMethod]
        public void TestMethod3()
        {
            List<string> InputCommands = new List<string>() {
                "cd /home",
                "cd /user/main",
                "pwd",
                "cd ../../../home/main",
                "pwd"
            };

            List<string> ExpectedOutput = new List<string>() {
                 "/home/user/main/",
                "/home/main/"
            };

            List<string> ActualOutput = SimulateCommands.Simulate(InputCommands);
            CollectionAssert.AreEqual(ExpectedOutput, ActualOutput);
        }
    }
}
