string pathRead = "C:\\hassan\\Backend\\1-backend\\backEnd_roadmap\\GAMEproject\\GAMEproject\\file.txt";
string pathWrite = "C:\\hassan\\Backend\\1-backend\\backEnd_roadmap\\GAMEproject\\GAMEproject\\output.txt";
//straming is best way for performance
//StreamReader fileOfSream = new StreamReader(pathRead);
//string line;
//StreamWriter fileOfSreamWrite = new StreamWriter(pathWrite);
//fileOfSreamWrite.WriteLine("this is the first line");// steaming file writing

//while ((line = fileOfSream.ReadLine()) != null)// steaming file reading
//{
//    fileOfSreamWrite.WriteLine(line);// steaming file writing
//}
//fileOfSreamWrite.Close();


//File is good when files is small and not big files
//read all file reading
//var fileOFfile = File.ReadAllLines(pathRead);
//foreach (var item in fileOFfile)
//{
//    Console.WriteLine(item);
//}
// file writing
//string contents = "this is the first line\n";
//File.WriteAllText(pathWrite,contents);//for writing text
//File.WriteAllLines(pathWrite, fileOFfile);//for writing collection of data
//File.AppendAllText(pathWrite, contents);//for appending text 
//File.AppendAllLines(pathWrite, fileOFfile);//for appending collection of data

//find files in directory
//if (File.Exists(pathRead))
//{
//    Console.WriteLine("File exists.");
//}