using System;
using System.Text;

namespace UnifiedFlashingPlatform
{
    public struct DirectoryEntry
    {
        public ulong size;
        public ulong fileSize;
        public ulong physicalSize;
        public EFIDateTime createTime;
        public EFIDateTime lastAccessTime;
        public EFIDateTime modificationTime;
        public ulong attribute;
        public string fileName;

        public static DirectoryEntry ReadFromBuffer(byte[] Buffer, int offset)
        {
            ulong size = BitConverter.ToUInt64(Buffer, offset);
            ulong fileSize = BitConverter.ToUInt64(Buffer, offset + 8);
            ulong physicalSize = BitConverter.ToUInt64(Buffer, offset + 16);
            EFIDateTime createTime = EFIDateTime.ReadFromBuffer(Buffer, offset + 24);
            EFIDateTime lastAccessTime = EFIDateTime.ReadFromBuffer(Buffer, offset + 40);
            EFIDateTime modificationTime = EFIDateTime.ReadFromBuffer(Buffer, offset + 56);
            ulong attribute = BitConverter.ToUInt64(Buffer, offset + 72);
            string fileName = Encoding.Unicode.GetString(Buffer, offset + 80, (int)(size - 80));

            return new DirectoryEntry()
            {
                size = size,
                fileSize = fileSize,
                physicalSize = physicalSize,
                createTime = createTime,
                lastAccessTime = lastAccessTime,
                modificationTime = modificationTime,
                attribute = attribute,
                fileName = fileName
            };
        }

        public override readonly string ToString()
        {
            return "Size: " + size +
            "- File Size: " + fileSize +
            "- Physical Size: " + physicalSize +
            "- Create Time: " + createTime.ToDateTime() +
            "- Last Access Time: " + lastAccessTime.ToDateTime() +
            "- Modification Time: " + modificationTime.ToDateTime() +
            "- Attribute: " + attribute +
            "- FileName: " + fileName;
        }
    }
}
