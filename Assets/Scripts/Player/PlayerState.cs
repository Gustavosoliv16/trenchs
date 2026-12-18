using UnityEngine;

/// <summary>
/// Passo 7 da spec: extensão do PlayerController com dodge (Req 5.1-5.6).
/// Adiciona estados de esquiva e parry ao enum.
/// </summary>
public enum PlayerState
{
    NaTrincheira,
    Saindo,
    Entrando,
    NoCampo,
    Esquivando,     // Passo 7: Dodge
    Atingido,       // Passo 4: Hit state
    Morto,          // Passo 4: Death state
    Parrying        // Passo 12: Parry
}
