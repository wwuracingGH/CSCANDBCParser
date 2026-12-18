interface IVehicleYapper {
    /* Sets up the yapper. returns true if successful, false if there was an issue. */
    bool SetupAndStartRecieving(DBCObj dbctouse);
    
    /* called when the yapper is unloaded */
    bool DisposeYapper();

    /* The recieve thread that runs parallel to the main thread and processes messages */
    protected void StartRecieveThread();
    protected void CleanupRecieveThread();

    /* sends CAN message */
    void SendCAN(int id, int dlc, ulong candata);

    /* Sets a value for a reprogramming node */
    void SetReprogramValue(int id, int newvalue);

    /* Asks for a reprogramming value to be set by the reader thread - non blocking */
    void RevealReprogramValue(int id);

    /* returns keyvaluepairs from all channels */ 
    Array GetAllDataFromChannel();

    /* adds a listener to be called whenever there is new data for a channel */
    void AddChannelListener(string channel, Action<ulong, object> listener);
}
