using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: builds a simple text PDF without external libraries.
    /// </summary>
    public static class SimplePdfWriter
    {
        public static void Write(string filePath, string title, IEnumerable<string> lines)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path is required.");
            }

            List<string> contentLines = new List<string> { title };
            contentLines.AddRange(lines);

            StringBuilder contentStream = new StringBuilder();
            contentStream.AppendLine("BT");
            contentStream.AppendLine("/F1 16 Tf");
            contentStream.AppendLine("50 760 Td");
            contentStream.AppendLine("(" + EscapePdfText(title) + ") Tj");
            contentStream.AppendLine("0 -28 Td");
            contentStream.AppendLine("/F1 11 Tf");

            foreach (string line in contentLines)
            {
                if (line == title)
                {
                    continue;
                }

                contentStream.AppendLine("(" + EscapePdfText(line) + ") Tj");
                contentStream.AppendLine("0 -18 Td");
            }

            contentStream.AppendLine("ET");

            string streamText = contentStream.ToString();
            byte[] streamBytes = Encoding.ASCII.GetBytes(streamText);

            using (FileStream file = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(file, Encoding.ASCII))
            {
                List<long> offsets = new List<long>();

                WriteLine(writer, "%PDF-1.4");

                offsets.Add(file.Position);
                WriteLine(writer, "1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj");

                offsets.Add(file.Position);
                WriteLine(writer, "2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj");

                offsets.Add(file.Position);
                WriteLine(writer,
                    "3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] " +
                    "/Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >> endobj");

                offsets.Add(file.Position);
                WriteLine(writer, "4 0 obj << /Length " + streamBytes.Length + " >> stream");
                writer.Write(streamBytes);
                WriteLine(writer, string.Empty);
                WriteLine(writer, "endstream endobj");

                offsets.Add(file.Position);
                WriteLine(writer, "5 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj");

                long xrefPosition = file.Position;
                WriteLine(writer, "xref");
                WriteLine(writer, "0 6");
                WriteLine(writer, "0000000000 65535 f ");
                foreach (long offset in offsets)
                {
                    WriteLine(writer, offset.ToString("0000000000") + " 00000 n ");
                }

                WriteLine(writer, "trailer << /Size 6 /Root 1 0 R >>");
                WriteLine(writer, "startxref");
                WriteLine(writer, xrefPosition.ToString());
                WriteLine(writer, "%%EOF");
            }
        }

        private static void WriteLine(BinaryWriter writer, string text)
        {
            writer.Write(Encoding.ASCII.GetBytes(text));
            writer.Write((byte)'\n');
        }

        private static string EscapePdfText(string text)
        {
            if (text == null)
            {
                return string.Empty;
            }

            return text
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }
    }
}
