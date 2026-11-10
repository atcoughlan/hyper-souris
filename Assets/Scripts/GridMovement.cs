using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GridMovement : MonoBehaviour
{
    [SerializeField] private bool isRepeatedMovement = false;
    [SerializeField] private float moveDuration = 0.1f;
    [SerializeField] private float gridSize = 1f;

    private bool isMoving = false;
    
    void Update()
    {
        if (!isMoving)
        {
            System.Func<Key, bool> inputFunction;
            if (isRepeatedMovement)
            {
                inputFunction = key => Keyboard.current[key].isPressed;
            }
            else
            {
                inputFunction = key => Keyboard.current[key].wasPressedThisFrame;
            }

            if (inputFunction(Key.UpArrow))
            {
                StartCoroutine(Move(Vector2.up));
            }
            else if (inputFunction(Key.DownArrow))
            {
                StartCoroutine(Move(Vector2.down));
            }
            else if (inputFunction(Key.LeftArrow))
            {
                StartCoroutine(Move(Vector2.left));
            }
            else if (inputFunction(Key.RightArrow))
            {
                StartCoroutine(Move(Vector2.right));
            }
        }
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
