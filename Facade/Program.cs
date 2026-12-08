using System;

class Cpu
{
    public void opencpu() => Console.WriteLine("open cpu");
}

class Memory
{
    public void openmemory() => Console.WriteLine("open memory");
}

class HardDrive
{
    public void openharddrive() => Console.WriteLine("open harddrive");
}

class ComputerFacade
{
    private readonly Cpu cpu = new Cpu();
    private readonly Memory memory = new Memory();
    private readonly HardDrive harddrive = new HardDrive();

    public void openComputer()
    {
        cpu.opencpu();
        memory.openmemory();
        harddrive.openharddrive();
    }
}

class Program
{
    static void Main()
    {
        ComputerFacade computer = new ComputerFacade();
        computer.openComputer();
    }
}
