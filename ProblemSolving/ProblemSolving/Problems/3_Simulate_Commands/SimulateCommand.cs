using System;
using System.Reflection;

public class SimulateCommands
{
    public static List<string> Outputs = new List<string>() { };

    public static List<string> Directories = new List<string>() { };
    public static bool IsAfterPwd = false;

    static void ReadCommands(List<string> InputCommands)
    {
        foreach (string strCommand in InputCommands)
        {
            ExecuteSingleCommand(strCommand);
        }
    }
    static void ExecuteSingleCommand(string strCommand)
    {
        int nCommandlength = strCommand.Length;
        string strAction = "";
        for (int i = 0; i < nCommandlength; i++)
        {
            if (strCommand[i] == ' ')
            {
                break;
            }
            strAction += strCommand[i];
        }
        FindAction(strAction, strCommand);
    }
    static void FindAction(string strAction, string strCommand)
    {
        switch (strAction)
        {
            case "cd":
                ChangeDirectory(strCommand);
                break;
            case "pwd":
                PrintCurrentWorkingDirectory();
                break;
            default:
                throw new Exception($"'{strAction}' is not recognized as an internal or external command");
        }
    }
    static void ChangeDirectory(string strCommand)
    {
        try
        {
            if (IsAfterPwd && strCommand[3] != '.')
            {
                Directories.Clear();
                IsAfterPwd = false;
            }

            IsAfterPwd = false;
            int nCommandlength = strCommand.Length;
            int i = 3;
            while (i < nCommandlength)
            {
                string strName = "";
                bool bIsOnlyDot = true;

                if (strCommand[i] != '/')
                {
                    while (i < nCommandlength && strCommand[i] != '/')
                    {
                        if (strCommand[i] != '.')
                        {
                            bIsOnlyDot = false;
                            strName += strCommand[i];
                            i++;
                        }
                        else
                        {
                            strName += strCommand[i];
                            i++;
                        }
                    }
                    if (bIsOnlyDot && strName.Length == 2 && Directories.Count > 0)
                    {
                        Directories.RemoveAt(Directories.Count - 1);
                        strName = "";
                    }
                    else if (bIsOnlyDot)
                    {
                        strName = "";
                        continue;
                    }
                    else if (!bIsOnlyDot)
                    {
                        Directories.Add(strName);
                        strName = "";
                    }
                    else { strName = ""; }
                }

                i++;
            }
        }
        catch (Exception e)
        {
            throw new Exception($"'{strCommand}' is not recognized as an internal or external command.");
        }
    }
    static void PrintCurrentWorkingDirectory()
    {
        string strPwd = "/";
        foreach (string strDirectory in Directories)
        {
            strPwd += strDirectory + "/";
        }
        IsAfterPwd = true;
        Outputs.Add(strPwd);
        Console.WriteLine(strPwd);
    }

    public static List<string> Simulate(List<string> InputCommands)
    {
        ReadCommands(InputCommands);

        return Outputs;
    }
}