using System.Text;

namespace AdventOfCode.Day4;

internal class Day4 : IDay
{
    public int DayNumber => 4;
    private const int MaxBarcodeLength = 8;
    private const char UnknownValue = '?';

    public async Task<string> GetPartOneResult(StreamReader inputReader)
    {
        var barcodeLengthCount = 0;

        while (true)
        {
            var barcode = await inputReader.ReadLineAsync();
            if (barcode is null)
                break;

            for (var patternLength = 1; patternLength <= MaxBarcodeLength; patternLength++)
            {
                if (!DoesBarcodeFitPatternLength(barcode, patternLength))
                    continue;

                barcodeLengthCount += patternLength;
                break;
            }
        }

        return barcodeLengthCount.ToString();
    }

    private bool DoesBarcodeFitPatternLength(string barcode, int patternLength)
    {
        var pattern = new char[patternLength];

        for (var barcodeCharIndex = 0; barcodeCharIndex < barcode.Length; barcodeCharIndex++)
        {
            var barcodeChar = barcode[barcodeCharIndex];
            if (barcodeChar == UnknownValue)
                continue;

            var indexInPattern = barcodeCharIndex % patternLength;
            if (pattern[indexInPattern] != 0 && pattern[indexInPattern] != barcodeChar)
                return false;

            pattern[indexInPattern] = barcodeChar;
        }

        return true;
    }

    public async Task<string> GetPartTwoResult(StreamReader inputReader)
    {
        var sb = new StringBuilder((int)inputReader.BaseStream.Length);

        while (true)
        {
            var barcodeLine = await inputReader.ReadLineAsync();
            if (barcodeLine is null)
                break;

            sb.Append(barcodeLine);
        }

        var patternLength = 1;

        var barcode = sb.ToString();
        while (true)
        {
            if (DoesBarcodeFitPatternLength(barcode, patternLength))
                break;

            patternLength++;
        }

        return patternLength.ToString();
    }
}