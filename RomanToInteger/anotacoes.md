# Romano para inteiro
### Desafio:
Receber um número romano(string) e converter em int.

- `I` pode ser colocado antes de `V`(5) e `X`(10) pra fazer 4 ou 9.
- `X` pode ser colocado antes de `L`(50) e `C`(100) pra fazer 40 ou 90.
- `C` pode ser colocado antes de `D`(500) e `M`(1000) pra fazer 4000 ou 9000.

Primeira coisa que eu preciso resolver é: como fazer o algoritmo
identificar o numeral romano?
Um `if` não daria certo. Seria muito trabalhoso e o tempo pra rodar
o programa seria alto.

Provavelmente vou precisar transformar `s` em array, e depois percorrer
o array e ir verificando cada caractere. Crio uma variável pra ir
somando os valores... talvez?

Posso verificar o tamanho de `s` e baseado nisso fazer a verificação 
dos valores, mas como?

>[!NOTE] Nota:
>`I`, `X` e `C` podem ser usados até 4 vezes antes de começarem a ser usados como subtrações.

Preciso verificar se o primeiro valor é menor que o segundo, e se for, preciso fazer a subtração.

Realmente, a única forma que eu vejo é verificar a quantidade que um mesmo algarismo se repete e adicionar a uma soma
(variável).

### MELHOR FORMA QUE ENCONTREI ATÉ O MOMENTO:
Criar arrays com todos os algarismos:
```csharp 
char[] algarismos = new char[7] { 'I', 'V', 'X', 'L', 'C', 'D', 'M' }

int[] valores = new int[7] { 1, 5, 10, 50, 100, 500, 1000 }
```

assim eu meio que consigo "linkar" os dois dentro de um `for`

**Lógica de soma e subtração:**
- Soma: se o `char` atual for igual ao algarismo, soma + 1
- Sub: se o próximo `char` é `==` ao próximo algarismo, diminui valor do index de `valores` do resultado.

## Dica do LeetCode:
Aqui eles fala que o que pode facilitar é o uso de `Map`, mas... não sei se vale a pena eu quebrar minha lógica 
atual pra testar isso...

De qualquer forma, aqui ta o meu código com a minha lógica atual:
```csharp
static int RomanToInt(string s)
{
    char[] algArr = s.ToCharArray();
    char[] algarismos = new char[7] { 'I', 'V', 'X', 'L', 'C', 'D', 'M' };
    int[] valores = new int[7] { 1, 5, 10, 50, 100, 500, 1000 };
    var sum = 0;

    for (var i = 0; i < algArr.Length; i++)
    {
        for (var j = 0; j < algarismos.Length; j++)
        {
            if (!(i < algArr.Length))
            {
                return sum;
            } else if (algArr[i + 1] <= algArr.Length && algarismos[j + 1] <= algarismos.Length)
            {
                sum -= Array.IndexOf(valores, valores[j]) == 0 ? 0 : valores[j - 1] ;
            }
            else
            {
                sum += valores[j];
            }
        }
    }

    Console.WriteLine(sum);
            
    return sum; 
}
```

~~Vou seguir a dica do LeetCode agora.~~

Deixa pra la, não consegui entender esse dica...

### Restrições:
- `s.length` é no minimo 1 e no máximo 15
- `s` pode ser apenas `["I", "V", "X", "L", "C", "D", "M"]`
- É **garantia** que `s` é um numeral romano de `[1, 3999]`