using System.Diagnostics;

const string configFilePath = "config.ini";

if (!File.Exists(configFilePath))
{
    var file = File.CreateText(configFilePath);
    file.Write("""
               processName = VRChat
               mainMicParameter = Strip[0].B2
               vrMicParameter = Strip[2].B2
               """);
    file.Close();   
}

string? GetValue(string key)
{
    foreach (var line in File.ReadAllLines(configFilePath))
    {
        var emptiedLine = line.Replace(" ", string.Empty);
        if (emptiedLine.StartsWith(key))
        {
            return emptiedLine.Replace(key, string.Empty).Replace("=", string.Empty);
        }
    }

    return null;
}

await SwitchMic(0f, 1f);

var procName = GetValue("processName");

while (true)
{
    Thread.Sleep(20000);
    if (Process.GetProcessesByName(procName).Length is 0)
        break;
}

await SwitchMic(1f, 0f);

return;

async Task SwitchMic(float mainMicValue, float vrMicValue)
{
    using (var _ = await VoiceMeeter.Remote.Initialize(Voicemeeter.RunVoicemeeterParam.VoicemeeterPotato).ConfigureAwait(false))
    {
        VoiceMeeter.Remote.SetParameter(GetValue("mainMicParameter"), mainMicValue);
        VoiceMeeter.Remote.SetParameter(GetValue("vrMicParameter"), vrMicValue);

        await Task.Delay(2000);
    }   
}