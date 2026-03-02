using System.Diagnostics;

await SwitchMic(0f, 1f);

while (true)
{
    Thread.Sleep(60000);
    if (Process.GetProcessesByName("VRChat").Length is 0)
        break;
}

await SwitchMic(1f, 0f);

return;

async Task SwitchMic(float mainMicValue, float vrMicValue)
{
    using (var _ = await VoiceMeeter.Remote.Initialize(Voicemeeter.RunVoicemeeterParam.VoicemeeterPotato).ConfigureAwait(false))
    {
        VoiceMeeter.Remote.SetParameter("Strip[0].B2", mainMicValue);
        VoiceMeeter.Remote.SetParameter("Strip[2].B2", vrMicValue);

        await Task.Delay(2000);
    }   
}