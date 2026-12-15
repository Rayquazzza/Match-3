using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PieceView<T> : BasePieceView where T : Piece
{
    public T TypedPiece { get; private set; }
    public override Piece BasePiece => TypedPiece;

    public override void BindBase(Piece piece)
    {
        if (piece is T typed)
            Bind(typed);
        else
            Debug.LogError($"[PieceView] Attendu {typeof(T).Name}, reçu {piece.GetType().Name}");
    }

    public virtual void Bind(T piece)
    {
        TypedPiece = piece;
    }
}