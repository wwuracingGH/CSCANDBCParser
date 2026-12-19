class Program {
    static void Main(string[] args) {
        DBCObj obj = DBCObj.fromFile("sigsremoved.dbc");
        
        //obj.getAllSignalInfo().ToList().ForEach(x => Console.WriteLine(string.Format($"{x.Key,-35}{x.Value.units,-15}\t{x.Value.comment}")));

        obj = DBCObj.fromFile("test.dbc");
        List<DBCObj.DataContainer> data = obj.parseSignalsFromFramedata(0x101, 0xFF800000FFFFFF00);
        data.ForEach(x => Console.WriteLine(x));
        Console.WriteLine();

        List<DBCObj.DataContainer> data2 = obj.parseSignalsFromFramedata(0x101, 0xFFFFFFFFFFFFFFFF);
        data2.ForEach(x => Console.WriteLine(x));
        Console.WriteLine();

        List<DBCObj.DataContainer> data3 = obj.parseSignalsFromFramedata(0x101, 0x40a000003f800000);
        data3.ForEach(x => Console.WriteLine(x));
        Console.WriteLine();
        
        List<DBCObj.DataContainer> data4 = obj.parseSignalsFromFramedata(0x101, 0x400921FB54442D18);
        data4.ForEach(x => Console.WriteLine(x));
        Console.WriteLine();

        obj = DBCObj.fromFile("sigsremoved.dbc");
        int i = 0;
        foreach (var f in Directory.GetFiles("/logs")) {
            FileData fdat = FileData.FromPath(f, obj);
            //fdat.Print();
            fdat.WriteToCSVFile(string.Format("test{0}.csv", i), 10);
            i++;
        }
    } 
}