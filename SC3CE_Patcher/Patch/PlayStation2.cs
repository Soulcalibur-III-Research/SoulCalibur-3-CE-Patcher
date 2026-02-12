using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC3CE_Patcher
{
    public class PlayStation2
    {

       
        /* Examples from the 2+ Patcher
        public static void MuseumUnlockBytes(FileStream fs, BinaryWriter bw)
        {
            //fs.Seek(0x195EE6, SeekOrigin.Begin);
            //Helper.writeInt16(bw, 0x2E, Patcher.endian); // Inferno
            fs.Seek(0x2FF706, SeekOrigin.Begin);
            Helper.writeInt16(bw, 0x2E, Patcher.endian); // Link
            fs.Seek(0x2FF70A, SeekOrigin.Begin);
            Helper.writeInt16(bw, 0x2E, Patcher.endian); // Spawn
        }

        public static void ArcadeEndings(FileStream fs, BinaryWriter bw)
        {
            short[] data = new short[4] { 0x004B, 0x000B, 0x0029, 0x0000 };
            fs.Seek(0x35A488, SeekOrigin.Begin);
            for (int i = 0; i < 4; i++) Helper.writeInt16(bw, data[i], Patcher.endian); // inferno
            fs.Seek(0x35A4C8, SeekOrigin.Begin);
            for (int i = 0; i < 4; i++) Helper.writeInt16(bw, data[i], Patcher.endian); // Link
            fs.Seek(0x35A4D8, SeekOrigin.Begin);
            for (int i = 0; i < 4; i++) Helper.writeInt16(bw, data[i], Patcher.endian); // spawn
        } */
        public static void CustomTalesOfSouls(FileStream fs, BinaryWriter bw)
        {
            fs.Seek(0x90BAC, SeekOrigin.Begin);
            Helper.writeInt16(bw, 1, Patcher.endian);//Change to OLK Entry 1

            fs.Seek(0x90BBC, SeekOrigin.Begin);
            Helper.writeInt16(bw, 80, Patcher.endian); //Shift the base of Textures to 80th entry
        }

        public static void Patch(string dolPath)
        {
            // patch elf
            using (FileStream fs = new FileStream(dolPath, FileMode.Open))
            {
                using (BinaryWriter bw = new BinaryWriter(fs))
                {

                    CustomTalesOfSouls(fs, bw);

                    Patcher.WriteString(Patcher.statusTextBox, String.Format("ELF patch successful!"));
                }
            }
        }
    }
}
