namespace Ryujinx.Horizon.Sdk.Socket.Types
{
    public struct LibraryConfigData
    {
#pragma warning disable CS0169 // Field is never used
        uint _version;         // Observed 1 on 2.0 LibAppletWeb, 2 on 3.0.
        
        uint _tcpTxBufSize;    // Size of the TCP transfer (send) buffer (initial or fixed).
        uint _tcpRxBufSize;    // Size of the TCP recieve buffer (initial or fixed).
        uint _tcpTxBufMaxSize; // Maximum size of the TCP transfer (send) buffer. If it is 0, the size of the buffer is fixed to its initial value.
        uint _tcpRxBufMaxSize; // Maximum size of the TCP receive buffer. If it is 0, the size of the buffer is fixed to its initial value.
        uint _udpTxBufSize;    // Size of the UDP transfer (send) buffer (typically 0x2400 bytes).
        uint _udpRxBufSize;    // Size of the UDP receive buffer (typically 0xA500 bytes).
        
        uint _sbEfficiency;    // Number of buffers for each socket (standard values range from 1 to 8).
#pragma warning restore CS0169 // Field is never used
    }
}
