/******************************************************************************
 * Class name    : Cpu6502                                                    *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Emulacija 8-bitnog mikroprocesora MOS 6502 sa svim zvaničnim               *
 * instrukcijama, načinima adresiranja i nezvaničnim NOP opkodovima.          *
 *                                                                            *
 *                                                     All the best,          *
 *                                                     Author                 *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  27.12.2026, Perić Željko                                  *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to it's main purpose , this program is licensed            *
 * under the therms of 'Free Software' licence agreement.               *
 *                                                                      *
 * If You do not know what those therms applies to                      *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by it's author       *
 * and then to redistribute it under the same author name ,             *
 * especially if it is incorrect.                                       *
 *                                                                      *
 * It is recommended that if You make improvement in program code ,     *
 * to make remarks of it and then to sign it with Your own name ,       *
 * for further redistribution as new major version of program.          *
 *                                                                      *
 * Author name and references of old program code version should be     *
 * kept , for tracking history of program development.                  *
 *                                                                      *
 * For any further information please contact code author at his email. *
 ************************************************************************/

/****************************************
 * List Of Revisions                    *
 ****************************************
 * Author : Perić Željko with Gemini AI *
 * Date   : 29.12.2026                  *
 * Faza 3 optimizacije: direktan        *
 * switch(opcode) u metodi Step()       *
 * umesto OpcodeEntry delegate tabele   *
 * i Nullable<ushort> alokacija.        *
 ****************************************
 * Author : Perić Željko with Gemini AI *
 * Date   : 27.12.2026                  *
 * Dodato zaglavlje i izvršena revizija *
 * komentara na srpskoj latinici.       *
 ****************************************/

using System.Runtime.CompilerServices;

namespace ORAO_BASKET.EMULATOR.Emulation;

public sealed class Cpu6502
{
    public const byte CarryFlag = 1 << 0;
    public const byte ZeroFlag = 1 << 1;
    public const byte InterruptFlag = 1 << 2;
    public const byte DecimalFlag = 1 << 3;
    public const byte BreakFlag = 1 << 4;
    public const byte UnusedFlag = 1 << 5;
    public const byte OverflowFlag = 1 << 6;
    public const byte NegativeFlag = 1 << 7;

    private readonly OraoMachine _bus;

    public byte A { get; set; }
    public byte X { get; set; }
    public byte Y { get; set; }
    public byte Sp { get; set; } = 0xFF;
    public ushort Pc { get; set; } = 0xFF89;
    public byte Flags { get; set; } = BreakFlag | UnusedFlag;
    public long Cycles { get; set; }

    public Cpu6502(OraoMachine bus)
    {
        _bus = bus;
    }

    public void ResetRegisters(ushort startPc)
    {
        A = 0;
        X = 0;
        Y = 0;
        Sp = 0xFF;
        Flags = BreakFlag | UnusedFlag;
        Pc = startPc;
        Cycles = 0;
    }

    public void ReturnFromSubroutine()
    {
        Pc = (ushort)((PopWord() + 1) & 0xFFFF);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool GetFlag(byte flag) => (Flags & flag) != 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetFlag(byte flag, bool value)
    {
        if (value)
            Flags = (byte)(Flags | flag);
        else
            Flags = (byte)(Flags & ~flag);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte SetNz(int value)
    {
        byte b = (byte)(value & 0xFF);
        SetFlag(ZeroFlag, b == 0);
        SetFlag(NegativeFlag, (b & 0x80) != 0);
        return b;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort ReadZeroPageWord(byte zpAddr)
    {
        byte lo = _bus.ReadByte(zpAddr);
        byte hi = _bus.ReadByte((byte)((zpAddr + 1) & 0xFF));
        return (ushort)((hi << 8) | lo);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrImm() => Pc;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrZp() => _bus.ReadByte(Pc);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrZpX() => (ushort)((_bus.ReadByte(Pc) + X) & 0xFF);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrZpY() => (ushort)((_bus.ReadByte(Pc) + Y) & 0xFF);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrAbs() => _bus.ReadWord(Pc);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrAbsX() => (ushort)((_bus.ReadWord(Pc) + X) & 0xFFFF);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrAbsY() => (ushort)((_bus.ReadWord(Pc) + Y) & 0xFFFF);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrIndX() => ReadZeroPageWord((byte)((_bus.ReadByte(Pc) + X) & 0xFF));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrIndY() => (ushort)((ReadZeroPageWord(_bus.ReadByte(Pc)) + Y) & 0xFFFF);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrIndirect()
    {
        ushort ptr = _bus.ReadWord(Pc);
        byte lo = _bus.ReadByte(ptr);
        ushort hiAddr = (ushort)((ptr & 0xFF00) | ((ptr + 1) & 0x00FF));
        byte hi = _bus.ReadByte(hiAddr);
        return (ushort)((hi << 8) | lo);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ushort AddrRel()
    {
        sbyte offset = (sbyte)_bus.ReadByte(Pc);
        return (ushort)((Pc + offset) & 0xFFFF);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void PushByte(byte value)
    {
        _bus.WriteByte((ushort)(0x0100 + Sp), value);
        Sp = (byte)((Sp - 1) & 0xFF);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte PopByte()
    {
        Sp = (byte)((Sp + 1) & 0xFF);
        return _bus.ReadByte((ushort)(0x0100 + Sp));
    }

    private void PushWord(ushort value)
    {
        PushByte((byte)((value >> 8) & 0xFF));
        PushByte((byte)(value & 0xFF));
    }

    private ushort PopWord()
    {
        byte lo = PopByte();
        byte hi = PopByte();
        return (ushort)((hi << 8) | lo);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Branch(byte flag, bool expected)
    {
        ushort addr = AddrRel();
        if (GetFlag(flag) == expected)
        {
            ushort nextPc = (ushort)((Pc + 1) & 0xFFFF);
            ushort targetPc = (ushort)((addr + 1) & 0xFFFF);
            Cycles += (nextPc & 0xFF00) != (targetPc & 0xFF00) ? 2 : 1;
            Pc = addr;
        }
        Pc = (ushort)((Pc + 1) & 0xFFFF);
        Cycles += 2;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Bit(ushort addr)
    {
        byte op = _bus.ReadByte(addr);
        SetFlag(ZeroFlag, (op & A) == 0);
        SetFlag(NegativeFlag, (op & NegativeFlag) != 0);
        SetFlag(OverflowFlag, (op & OverflowFlag) != 0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Compare(byte registerValue, byte op)
    {
        int diff = registerValue - op;
        SetFlag(CarryFlag, diff >= 0);
        SetNz(diff);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AslMem(ushort addr)
    {
        byte op = _bus.ReadByte(addr);
        SetFlag(CarryFlag, (op & 0x80) != 0);
        _bus.WriteByte(addr, SetNz((op << 1) & 0xFE));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void LsrMem(ushort addr)
    {
        byte op = _bus.ReadByte(addr);
        SetFlag(NegativeFlag, false);
        SetFlag(CarryFlag, (op & 1) != 0);
        byte shifted = (byte)((op >> 1) & 0x7F);
        _bus.WriteByte(addr, shifted);
        SetFlag(ZeroFlag, shifted == 0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RolMem(ushort addr)
    {
        byte op = _bus.ReadByte(addr);
        int val = (op << 1) + (GetFlag(CarryFlag) ? 1 : 0);
        SetFlag(CarryFlag, val > 255);
        _bus.WriteByte(addr, SetNz(val & 0xFF));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RorMem(ushort addr)
    {
        byte op = _bus.ReadByte(addr);
        int carryBit = GetFlag(CarryFlag) ? 128 : 0;
        int val = (op >> 1) | carryBit;
        SetFlag(CarryFlag, (op & 1) != 0);
        _bus.WriteByte(addr, SetNz(val));
    }

    private void Adc(byte arg)
    {
        int carryIn = GetFlag(CarryFlag) ? 1 : 0;

        if (!GetFlag(DecimalFlag))
        {
            int sum = arg + A + carryIn;
            bool overflow = ((~(arg ^ A)) & (A ^ sum) & 0x80) != 0;
            SetFlag(OverflowFlag, overflow);
            SetFlag(CarryFlag, sum > 255);
            A = SetNz(sum);
            return;
        }

        int lo = (A & 0x0F) + (arg & 0x0F) + carryIn;
        if (lo > 9)
            lo += 6;

        int hi = (A >> 4) + (arg >> 4) + (lo > 0x0F ? 1 : 0);
        int binSum = A + arg + carryIn;
        SetFlag(ZeroFlag, (binSum & 0xFF) == 0);
        SetFlag(NegativeFlag, (hi & 0x08) != 0);
        SetFlag(OverflowFlag, ((~(A ^ arg)) & (A ^ (hi << 4)) & 0x80) != 0);

        if (hi > 9)
            hi += 6;

        SetFlag(CarryFlag, hi > 0x0F);
        A = (byte)(((hi & 0x0F) << 4) | (lo & 0x0F));
    }

    private void Sbc(byte arg)
    {
        if (!GetFlag(DecimalFlag))
        {
            Adc((byte)~arg);
            return;
        }

        int borrow = GetFlag(CarryFlag) ? 0 : 1;
        int lo = (A & 0x0F) - (arg & 0x0F) - borrow;
        int hi = (A >> 4) - (arg >> 4);

        if (lo < 0)
        {
            lo -= 6;
            hi -= 1;
        }

        if (hi < 0)
            hi -= 6;

        int binDiff = A - arg - borrow;
        SetFlag(CarryFlag, binDiff >= 0);
        SetFlag(ZeroFlag, (binDiff & 0xFF) == 0);
        SetFlag(NegativeFlag, (binDiff & 0x80) != 0);
        SetFlag(OverflowFlag, (((A ^ arg) & (A ^ binDiff)) & 0x80) != 0);
        A = (byte)(((hi & 0x0F) << 4) | (lo & 0x0F));
    }

    public void Step()
    {
        byte opcode = _bus.ReadByte(Pc);
        Pc = (ushort)((Pc + 1) & 0xFFFF);

        switch (opcode)
        {
            // Transferi i stek
            case 0xAA:
                X = SetNz(A);
                Cycles += 2;
                break;         // TAX
            case 0x8A:
                A = SetNz(X);
                Cycles += 2;
                break;        // TXA
            case 0xA8:
                Y = SetNz(A);
                Cycles += 2;
                break;        // TAY
            case 0x98:
                A = SetNz(Y);
                Cycles += 2;
                break;        // TYA
            case 0xBA:
                X = SetNz(Sp);
                Cycles += 2;
                break;        // TSX
            case 0x9A:
                Sp = X;
                Cycles += 2;
                break;        // TXS
            case 0x08:
                PushByte((byte)(Flags | BreakFlag | UnusedFlag));
                Cycles += 3;
                break;        // PHP
            case 0x48:
                PushByte(A);
                Cycles += 3;
                break;        // PHA
            case 0x28:
                Flags = (byte)((PopByte() & ~BreakFlag) | UnusedFlag);
                Cycles += 4;
                break;        // PLP
            case 0x68:
                A = SetNz(PopByte());
                Cycles += 4;
                break;        // PLA

            // NOP i nezvanični NOP opkodovi
            case 0xEA:
            case 0x1A:
            case 0x3A:
            case 0x5A:
            case 0x7A:
            case 0xDA:
            case 0xFA:
                Cycles += 2;
                break;
            case 0x80:
            case 0x82:
            case 0x89:
            case 0xC2:
            case 0xE2:
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0x04:
            case 0x44:
            case 0x64:
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x14:
            case 0x34:
            case 0x54:
            case 0x74:
            case 0xD4:
            case 0xF4:
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x0C:
            case 0x1C:
            case 0x3C:
            case 0x5C:
            case 0x7C:
            case 0xDC:
            case 0xFC:
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;

            // Load A / X / Y
            case 0xA9:
                A = SetNz(_bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0xA5:
                A = SetNz(_bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0xB5:
                A = SetNz(_bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xAD:
                A = SetNz(_bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xBD:
                A = SetNz(_bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0xB9:
                A = SetNz(_bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0xA1:
                A = SetNz(_bus.ReadByte(AddrIndX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0xB1:
                A = SetNz(_bus.ReadByte(AddrIndY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            case 0xA2:
                X = SetNz(_bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0xA6:
                X = SetNz(_bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0xB6:
                X = SetNz(_bus.ReadByte(AddrZpY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xAE:
                X = SetNz(_bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xBE:
                X = SetNz(_bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;

            case 0xA0:
                Y = SetNz(_bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0xA4:
                Y = SetNz(_bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0xB4:
                Y = SetNz(_bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xAC:
                Y = SetNz(_bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xBC:
                Y = SetNz(_bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;

            // Store A / X / Y
            case 0x85:
                _bus.WriteByte(AddrZp(), A);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x95:
                _bus.WriteByte(AddrZpX(), A);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x8D:
                _bus.WriteByte(AddrAbs(), A);
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x9D:
                _bus.WriteByte(AddrAbsX(), A);
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x99:
                _bus.WriteByte(AddrAbsY(), A);
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x81:
                _bus.WriteByte(AddrIndX(), A);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x91:
                _bus.WriteByte(AddrIndY(), A);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            case 0x86:
                _bus.WriteByte(AddrZp(), X);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x96:
                _bus.WriteByte(AddrZpY(), X);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x8E:
                _bus.WriteByte(AddrAbs(), X);
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;

            case 0x84:
                _bus.WriteByte(AddrZp(), Y);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x94:
                _bus.WriteByte(AddrZpX(), Y);
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x8C:
                _bus.WriteByte(AddrAbs(), Y);
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;

            // Logičke instrukcije AND / ORA / EOR / BIT
            case 0x29:
                A = SetNz(A & _bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0x25:
                A = SetNz(A & _bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x35:
                A = SetNz(A & _bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x2D:
                A = SetNz(A & _bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x3D:
                A = SetNz(A & _bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x39:
                A = SetNz(A & _bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x21:
                A = SetNz(A & _bus.ReadByte(AddrIndX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x31:
                A = SetNz(A & _bus.ReadByte(AddrIndY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            case 0x09:
                A = SetNz(A | _bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0x05:
                A = SetNz(A | _bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x15:
                A = SetNz(A | _bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x0D:
                A = SetNz(A | _bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x1D:
                A = SetNz(A | _bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x19:
                A = SetNz(A | _bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x01:
                A = SetNz(A | _bus.ReadByte(AddrIndX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x11:
                A = SetNz(A | _bus.ReadByte(AddrIndY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            case 0x49:
                A = SetNz(A ^ _bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0x45:
                A = SetNz(A ^ _bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x55:
                A = SetNz(A ^ _bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x4D:
                A = SetNz(A ^ _bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x5D:
                A = SetNz(A ^ _bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x59:
                A = SetNz(A ^ _bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x41:
                A = SetNz(A ^ _bus.ReadByte(AddrIndX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x51:
                A = SetNz(A ^ _bus.ReadByte(AddrIndY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            case 0x24:
                Bit(AddrZp());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x2C:
                Bit(AddrAbs());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;

            // Flegovi
            case 0x18:
                SetFlag(CarryFlag, false);
                Cycles += 2;
                break;
            case 0x38:
                SetFlag(CarryFlag, true);
                Cycles += 2;
                break;
            case 0xD8:
                SetFlag(DecimalFlag, false);
                Cycles += 2;
                break;
            case 0xF8:
                SetFlag(DecimalFlag, true);
                Cycles += 2;
                break;
            case 0x58:
                SetFlag(InterruptFlag, false);
                Cycles += 2;
                break;
            case 0x78:
                SetFlag(InterruptFlag, true);
                Cycles += 2;
                break;
            case 0xB8:
                SetFlag(OverflowFlag, false);
                Cycles += 2;
                break;

            // INC / DEC / INX / INY / DEX / DEY
            case 0xE8:
                X = SetNz(X + 1);
                Cycles += 2;
                break;
            case 0xC8:
                Y = SetNz(Y + 1);
                Cycles += 2;
                break;
            case 0xCA:
                X = SetNz(X - 1);
                Cycles += 2;
                break;
            case 0x88:
                Y = SetNz(Y - 1);
                Cycles += 2;
                break;

            case 0xE6:
            { ushort a = AddrZp(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) + 1)); Pc = (ushort)((Pc + 1) & 0xFFFF); Cycles += 5; break; }
            case 0xF6:
            { ushort a = AddrZpX(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) + 1)); Pc = (ushort)((Pc + 1) & 0xFFFF); Cycles += 6; break; }
            case 0xEE:
            { ushort a = AddrAbs(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) + 1)); Pc = (ushort)((Pc + 2) & 0xFFFF); Cycles += 6; break; }
            case 0xFE:
            { ushort a = AddrAbsX(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) + 1)); Pc = (ushort)((Pc + 2) & 0xFFFF); Cycles += 7; break; }

            case 0xC6:
            { ushort a = AddrZp(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) - 1)); Pc = (ushort)((Pc + 1) & 0xFFFF); Cycles += 5; break; }
            case 0xD6:
            { ushort a = AddrZpX(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) - 1)); Pc = (ushort)((Pc + 1) & 0xFFFF); Cycles += 6; break; }
            case 0xCE:
            { ushort a = AddrAbs(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) - 1)); Pc = (ushort)((Pc + 2) & 0xFFFF); Cycles += 6; break; }
            case 0xDE:
            { ushort a = AddrAbsX(); _bus.WriteByte(a, SetNz(_bus.ReadByte(a) - 1)); Pc = (ushort)((Pc + 2) & 0xFFFF); Cycles += 7; break; }

            // Shift i Rotate (ASL, LSR, ROL, ROR)
            case 0x0A:
                SetFlag(CarryFlag, (A & 0x80) != 0);
                A = SetNz((A << 1) & 0xFE);
                Cycles += 2;
                break;
            case 0x06:
                AslMem(AddrZp());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x16:
                AslMem(AddrZpX());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x0E:
                AslMem(AddrAbs());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x1E:
                AslMem(AddrAbsX());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 7;
                break;

            case 0x4A:
                SetFlag(NegativeFlag, false);
                SetFlag(CarryFlag, (A & 1) != 0);
                A = (byte)((A >> 1) & 0x7F);
                SetFlag(ZeroFlag, A == 0);
                Cycles += 2;
                break;
            case 0x46:
                LsrMem(AddrZp());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x56:
                LsrMem(AddrZpX());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x4E:
                LsrMem(AddrAbs());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x5E:
                LsrMem(AddrAbsX());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 7;
                break;

            case 0x2A:
            { int val = (A << 1) + (GetFlag(CarryFlag) ? 1 : 0); SetFlag(CarryFlag, val > 255); A = SetNz(val & 0xFF); Cycles += 2; break; }
            case 0x26:
                RolMem(AddrZp());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x36:
                RolMem(AddrZpX());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x2E:
                RolMem(AddrAbs());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x3E:
                RolMem(AddrAbsX());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 7;
                break;

            case 0x6A:
            { int carryBit = GetFlag(CarryFlag) ? 128 : 0; int val = (A >> 1) | carryBit; SetFlag(CarryFlag, (A & 1) != 0); A = SetNz(val); Cycles += 2; break; }
            case 0x66:
                RorMem(AddrZp());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x76:
                RorMem(AddrZpX());
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x6E:
                RorMem(AddrAbs());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x7E:
                RorMem(AddrAbsX());
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 7;
                break;

            // ADC / SBC
            case 0x69:
                Adc(_bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0x65:
                Adc(_bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0x75:
                Adc(_bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x6D:
                Adc(_bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0x7D:
                Adc(_bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x79:
                Adc(_bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0x61:
                Adc(_bus.ReadByte(AddrIndX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0x71:
                Adc(_bus.ReadByte(AddrIndY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            case 0xE9:
                Sbc(_bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0xE5:
                Sbc(_bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0xF5:
                Sbc(_bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xED:
                Sbc(_bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xFD:
                Sbc(_bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0xF9:
                Sbc(_bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0xE1:
                Sbc(_bus.ReadByte(AddrIndX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0xF1:
                Sbc(_bus.ReadByte(AddrIndY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            // CMP / CPX / CPY
            case 0xC9:
                Compare(A, _bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0xC5:
                Compare(A, _bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0xD5:
                Compare(A, _bus.ReadByte(AddrZpX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xCD:
                Compare(A, _bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;
            case 0xDD:
                Compare(A, _bus.ReadByte(AddrAbsX()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0xD9:
                Compare(A, _bus.ReadByte(AddrAbsY()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 5;
                break;
            case 0xC1:
                Compare(A, _bus.ReadByte(AddrIndX()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;
            case 0xD1:
                Compare(A, _bus.ReadByte(AddrIndY()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 6;
                break;

            case 0xE0:
                Compare(X, _bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0xE4:
                Compare(X, _bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0xEC:
                Compare(X, _bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;

            case 0xC0:
                Compare(Y, _bus.ReadByte(AddrImm()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 2;
                break;
            case 0xC4:
                Compare(Y, _bus.ReadByte(AddrZp()));
                Pc = (ushort)((Pc + 1) & 0xFFFF);
                Cycles += 3;
                break;
            case 0xCC:
                Compare(Y, _bus.ReadByte(AddrAbs()));
                Pc = (ushort)((Pc + 2) & 0xFFFF);
                Cycles += 4;
                break;

            // Skokovi, potprogrami, prekidi i povratci
            case 0x4C:
            { ushort a = AddrAbs(); Pc = a; Cycles += 3; break; }
            case 0x6C:
            { ushort a = AddrIndirect(); Pc = a; Cycles += 5; break; }
            case 0x20:
            {
                ushort a = AddrAbs();
                PushWord((ushort)((Pc + 1) & 0xFFFF));
                Pc = a;
                Cycles += 6;
                break;
            }
            case 0x60:
                Pc = (ushort)((PopWord() + 1) & 0xFFFF);
                Cycles += 6;
                break; // RTS
            case 0x40:
                Flags = (byte)(PopByte() | BreakFlag | UnusedFlag);
                Pc = PopWord();
                Cycles += 6;
                break; // RTI
            case 0x00:
                PushWord((ushort)((Pc + 1) & 0xFFFF));
                SetFlag(BreakFlag, true);
                PushByte((byte)(Flags | BreakFlag | UnusedFlag));
                SetFlag(InterruptFlag, true);
                Pc = _bus.ReadWord(0xFFFE);
                Cycles += 7;
                break; // BRK

            // Grananja
            case 0xB0:
                Branch(CarryFlag, true);
                break; // BCS
            case 0x90:
                Branch(CarryFlag, false);
                break; // BCC
            case 0xF0:
                Branch(ZeroFlag, true);
                break; // BEQ
            case 0xD0:
                Branch(ZeroFlag, false);
                break; // BNE
            case 0x30:
                Branch(NegativeFlag, true);
                break; // BMI
            case 0x10:
                Branch(NegativeFlag, false);
                break; // BPL
            case 0x70:
                Branch(OverflowFlag, true);
                break; // BVS
            case 0x50:
                Branch(OverflowFlag, false);
                break; // BVC

            // Ostali neimplementirani opkodovi ponašaju se kao NOP (2 ciklusa)
            default:
                Cycles += 2;
                break;
        }
    }
}
