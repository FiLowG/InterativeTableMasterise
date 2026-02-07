using UnityEngine;
using extOSC;

public class SendMultipleOSC : MonoBehaviour
{
    public OSCTransmitter transmitter;  // Assign this in Unity Inspector

    public string address1 = "/button1";  // OSC address for button 1
    public int value1 = 1;  // Value to send for button 1

    public string address2 = "/button2";  // OSC address for button 2
    public int value2 = 2;  // Value to send for button 2

    public string address3 = "/button3";  // OSC address for button 3
    public int value3 = 3;  // Value to send for button 3

    public string address4 = "/button4";  // OSC address for button 4
    public int value4 = 4;  // Value to send for button 4

    public string turnBackAddress = "/turnback";  // OSC address for turn back button
    public int turnBackValue = 0;  // Value to send for turn back (assuming 0, adjust as needed)

    // Method to send OSC message for button 1
    public void OnButtonPress1()
    {
        SendOSCMessage(address1, value1);
    }

    // Method to send OSC message for button 2
    public void OnButtonPress2()
    {
        SendOSCMessage(address2, value2);
    }

    // Method to send OSC message for button 3
    public void OnButtonPress3()
    {
        SendOSCMessage(address3, value3);
    }

    // Method to send OSC message for button 4
    public void OnButtonPress4()
    {
        SendOSCMessage(address4, value4);
    }

    // Method to send OSC message for turn back button
    public void OnTurnBackPress()
    {
        SendOSCMessage(turnBackAddress, turnBackValue);
    }

    // Send OSC message with address and value
    private void SendOSCMessage(string address, int value)
    {
        var message = new OSCMessage(address);
        message.AddValue(OSCValue.Int(value));  // Add the value
        transmitter.Send(message);  // Send the message
    }
}