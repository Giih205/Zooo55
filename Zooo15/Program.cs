using System;
using System.Collections.Generic;

interface IAnimal
{
    string EmitirSom();
}

abstract class Animal : IAnimal
{
    private string nome;

    public Animal(string nome)
    {
        this.nome = nome;
    }

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public abstract string EmitirSom();
}


class Cachorro : Animal
{
    public Cachorro() : base("Cachorro") { }

    public override string EmitirSom()
    {
        return "Au Au!";
    }
}

class Galo : Animal
{
    public Galo() : base("Galo") { }

    public override string EmitirSom()
    {
        return "Cocoricó!";
    }
}

class Porco : Animal
{
    public Porco() : base("Porco") { }

    public override string EmitirSom()
    {
        return "Oinc Oinc!";
    }
}

class Ovelha : Animal
{
    public Ovelha() : base("Ovelha") { }

    public override string EmitirSom()
    {
        return "Bee Bee!";
    }
}

class Pato : Animal
{
    public Pato() : base("Pato") { }

    public override string EmitirSom()
    {
        return "Quá Quá!";
    }
}

class Gato : Animal
{
    public Gato() : base("Gato") { }

    public override string EmitirSom()
    {
        return "Miau Miau!";
    }
}

class Leao : Animal
{
    public Leao() : base("Leao") { }

    public override string EmitirSom()
    {
        return "Roarr!";
    }
}

class Program
{
    static void Main()
    {
       
        Dictionary <string, Animal> animais = new Dictionary <string, Animal>
        {
            { "cachorro", new Cachorro() },
            { "galo",     new Galo()     },
            { "porco", new Porco()   },
            { "ovelha",  new Ovelha() },
            { "pato",   new Pato()      },
            { "gato",     new Gato()     },
            { "leao",     new Leao()     },

        };

        Console.WriteLine(" Sistema de Zoo ");

        while (true)
        {
            Console.Write("\nDigite o tipo do animal (ou 'sair' para encerrar): ");
            string entrada = Console.ReadLine().Trim().ToLower();

            if (entrada == "sair") break;

            if (animais.ContainsKey(entrada))
            {
                Animal animal = animais[entrada];
                Console.WriteLine($"{animal.Nome} faz: {animal.EmitirSom()}");
            }
            else
            {
                Console.WriteLine("Animal não cadastrado no sistema!");
            }
        }

        Console.WriteLine("Encerrando o sistema...");
    }
}

