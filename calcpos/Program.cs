using calcpos;

PilaAr p = new PilaAr();
string valor="";
Console.WriteLine("ingrsese numeros o signo de operacion a la pila: ");
valor = Console.ReadLine();


    if (int.TryParse(valor, out int numero))
    {
        p.Push(numero);

    }
    else if(valor=="+"||valor=="-"|| valor == "*" || valor == "/")
{
    int b = p.Pop();
    int A = p.Pop();
    int resultado = 0;
    switch (valor)
    {
        case "+":
            resultado = A + b;
            break;
        case "-":
            resultado = A - b;
            break;
        case "*":
            resultado = A * b;
            break;
        case "/":
            resultado = A / b;
            break;
    }
    p.Push(resultado);
}

//Console.WriteLine(p.Top().ToString());
//Console.WriteLine(p.ToString());
