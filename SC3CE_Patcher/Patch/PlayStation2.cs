using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
//using System.BitConverter;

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
            //"StoryOP"
            fs.Seek(0x90BAC, SeekOrigin.Begin);
            Helper.writeInt16(bw, 1, Patcher.endian);//Change to OLK Entry 1

            fs.Seek(0x90BBC, SeekOrigin.Begin);
            Helper.writeInt16(bw, 80, Patcher.endian); //Shift the base of Textures to 80th entry

            //Back in OLK 3 Shift stuff down. Now we have enough room for 80 chars
            fs.Seek(0x90D20, SeekOrigin.Begin);
            Helper.writeInt16(bw, 0x3ae, Patcher.endian);



            //StoryCtr
            fs.Seek(0x910F0, SeekOrigin.Begin);
            Helper.writeInt16(bw, 1, Patcher.endian);//Change to OLK Entry 1
            
            fs.Seek(0x9110C, SeekOrigin.Begin);
            Helper.writeInt16(bw, -1, Patcher.endian);//Move start to -1 (Why Mitsu is ID 1 so now he is the 0th entry)

            //Again cuz the game coded it this way....
            fs.Seek(0x91128, SeekOrigin.Begin);
            Helper.writeInt16(bw, 1, Patcher.endian);//Change to OLK Entry 1
            
            fs.Seek(0x9113C, SeekOrigin.Begin);
            Helper.writeInt16(bw, -1, Patcher.endian);//Move start to -1 (Why Mitsu is ID 1 so now he is the 0th entry)

        }

        public static void Unk(FileStream fs, BinaryWriter bw)
        {
            //Something todo with Player initalzation....
            fs.Seek(0xA7738, SeekOrigin.Begin);
            Helper.writeInt16(bw, 0x1C0, Patcher.endian);//Changed 0x168 to 0x1C0 (88 larger)
        }
        public static void VoiceLineFix(FileStream fs, BinaryWriter bw)
        {
            // 480.0 now 580.0
            fs.Seek(0xA7C6C, SeekOrigin.Begin);
            Helper.writeFloat16(bw, 580.0f);

            // 240.0 now 290.0
            fs.Seek(0xA7DD8, SeekOrigin.Begin);
            Helper.writeFloat16(bw, 290.0f);

            // 480 now 580
            fs.Seek(0xA7EA4, SeekOrigin.Begin);
            Helper.writeInt16(bw, 580 ,Patcher.endian);

            // 355.0 now 400.0
            fs.Seek(0xAC098, SeekOrigin.Begin);
            Helper.writeFloat16(bw, 400.0f);
        }
        public static void NTerrorNameFix(FileStream fs, BinaryWriter bw)
        {
            // It just to dam long
            char[] CAPS = "N. TERROR\0\0\0".ToCharArray();
            char[] Eng = "N. Terror\0\0\0".ToCharArray();
            char[] Enc = "N.$13 $l4TE$l6RR$l4OR\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0".ToCharArray();
            fs.Seek(0x493700, SeekOrigin.Begin);
            bw.Write(CAPS);
            fs.Seek(0x493710, SeekOrigin.Begin);
            bw.Write(Eng);
            fs.Seek(0x493720, SeekOrigin.Begin);
            bw.Write(Enc);

        }
        public static void InfernoNameFix(FileStream fs, BinaryWriter bw)
        {
            // Replace WILL-O'-THE-WISP to INFERNO
            char[] CAPS = "INFERNO\0\0\0\0\0\0\0\0\0".ToCharArray();
            char[] Eng = "Inferno\0\0\0\0\0\0\0\0\0\0".ToCharArray();
            char[] Enc = "I$l5N$l3F$l5ER$l5NO\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0".ToCharArray();
            fs.Seek(0x493768, SeekOrigin.Begin);
            bw.Write(CAPS);
            fs.Seek(0x493780, SeekOrigin.Begin);
            bw.Write(Eng);
            fs.Seek(0x493798, SeekOrigin.Begin);
            bw.Write(Enc);

        }

        public static void BonusCSS(FileStream fs, BinaryWriter bw)
        {
            fs.Seek(0x4A5A90, SeekOrigin.Begin);
            bw.Write((byte)0x43); // Hwang to Arthur
            fs.Seek(0x4A5A91, SeekOrigin.Begin);
            bw.Write((byte)0x54); // Li Long to Revenant
            fs.Seek(0x4A5A92, SeekOrigin.Begin);
            bw.Write((byte)0x42); // Arthur to Greed
            fs.Seek(0x4A5A93, SeekOrigin.Begin);
            bw.Write((byte)0x41); // Revenant to Miser
            fs.Seek(0x4A5A94, SeekOrigin.Begin);
            bw.Write((byte)0x46); // Greed to Valeria
            fs.Seek(0x4A5A95, SeekOrigin.Begin);
            bw.Write((byte)0x47); // Miser to Hualin
            fs.Seek(0x4A5A96, SeekOrigin.Begin);
            bw.Write((byte)0x4F); // Valeria to Lynette
            fs.Seek(0x4A5A97, SeekOrigin.Begin);
            bw.Write((byte)0x4E); // Hualin to Abelia
            fs.Seek(0x4A5A98, SeekOrigin.Begin);
            bw.Write((byte)0x45); // Lynette to Luna
            fs.Seek(0x4A5A99, SeekOrigin.Begin);
            bw.Write((byte)0x48); // Abelia to Girardot
            fs.Seek(0x4A5A9A, SeekOrigin.Begin);
            bw.Write((byte)0x4C); // Luna to Chester
            fs.Seek(0x4A5A9B, SeekOrigin.Begin);
            bw.Write((byte)0x4A); // Girardot to Demuth
            fs.Seek(0x4A5A9C, SeekOrigin.Begin);
            bw.Write((byte)0x4B); // Chester to Aurelia
            fs.Seek(0x4A5A9D, SeekOrigin.Begin);
            bw.Write((byte)0x4D); // Demuth to Strife
            fs.Seek(0x4A5A9E, SeekOrigin.Begin);
            bw.Write((byte)0x26); // Aurelia to abyss
            fs.Seek(0x4A5A9F, SeekOrigin.Begin);
            bw.Write((byte)0x27); // Strife to Night Terror
            fs.Seek(0x4A5AA0, SeekOrigin.Begin);
            bw.Write((byte)0x00); // Amy to Null
        }

        public static void CSS(FileStream fs, BinaryWriter bw)
        {
            byte[] data1 = new byte[7] { 0xF3, 0x00, 0x01, 0x0C, 0x07, 0x00, 0x00 };
            fs.Seek(0x4A5C76, SeekOrigin.Begin);
            bw.Write(data1); // Random Creation to Bonus Characters

            byte[] data2 = new byte[5] { 0x51, 0x00, 0x01, 0x3F, 0x07 };
            fs.Seek(0x4A5CB2, SeekOrigin.Begin);
            bw.Write(data2); // Memorycard1 to Li Long

            byte[] data3 = new byte[5] { 0xF1, 0x00, 0x01, 0x06, 0x00 };
            fs.Seek(0x4A5CE2, SeekOrigin.Begin);
            bw.Write(data3); // Olcadan to MemoryCard1

            byte[] data4 = new byte[5] { 0x30, 0x00, 0x01, 0x52, 0x00 };
            fs.Seek(0x4A5CEE, SeekOrigin.Begin);
            bw.Write(data4); // Bonus characters to Amy

            byte[] data5 = new byte[4] { 0x25, 0x00, 0x02, 0x3C };
            fs.Seek(0x4A5CFA, SeekOrigin.Begin);
            bw.Write(data5); // Cervantes to Olcadan

            byte[] data6 = new byte[4] { 0x14, 0x00, 0x02, 0x2C };
            fs.Seek(0x4A5D06, SeekOrigin.Begin);
            bw.Write(data6); // Lizardman to Cervantes

            byte[] data7 = new byte[5] { 0x0E, 0x00, 0x02, 0x24, 0x00 };
            fs.Seek(0x4A5D12, SeekOrigin.Begin);
            bw.Write(data7); // Abyss to Lizardman

            byte[] data8 = new byte[5] { 0x44, 0x00, 0x01, 0x3E, 0x07 };
            fs.Seek(0x4A5D1E, SeekOrigin.Begin);
            bw.Write(data8); // MemoryCard2 to Hwang
        }

        /*
        OLK names
        1 - motinfo
        2 - cpudata
        3 - cdata
        4 - event
        5 - stage
        6 - creation
        7 - human
        8 - contac
        */
        public static void Patch(string dolPath)
        {
            // patch elf
            using (FileStream fs = new FileStream(dolPath, FileMode.Open))
            {
                using (BinaryWriter bw = new BinaryWriter(fs))
                {

                    CustomTalesOfSouls(fs, bw);
                    Unk(fs, bw);
                    VoiceLineFix(fs, bw);
                    NTerrorNameFix(fs, bw);
                    InfernoNameFix(fs, bw);
                    BonusCSS(fs, bw);
                    CSS(fs, bw);

                    Patcher.WriteString(Patcher.statusTextBox, String.Format("ELF patch successful!"));
                }
            }
        }
    }
}
