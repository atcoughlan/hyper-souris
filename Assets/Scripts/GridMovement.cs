using System.Collections;
using UnityEngine;

public class GridMovement : MonoBehaviour
{
    [SerializeField] private float moveDuration = 0.1f;
    [SerializeField] private float gridSize = 1f;

    private bool isMoving = false;

    public void MoveTo(Vector2 targetPosition)
    {
        // pour linstant je laisse en commentaire parce quon veut que le nouveau json dicte
        // la position peu importe si le mouvement est fini, mais en theorie le move sera moins
        // long que le delai denvoi entre les json
        
        // if (isMoving)
        //    return;

        Vector2 direction = targetPosition - (Vector2)transform.position;

        StartCoroutine(Move(direction));
    }

    private IEnumerator Move(Vector2 direction)
    { 
        isMoving = true;

        Vector2 startPos = transform.position;
        Vector2 endPos = startPos + direction * gridSize;

        float elapsedTime = 0;
        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            float percent = elapsedTime / moveDuration;
            transform.position = Vector2.Lerp(startPos, endPos, percent);
            yield return null;
        }

        transform.position = endPos;

        isMoving = false;
    }
}
