using UnityEngine;
using System.Collections.Generic; // Needed for List

// Attach this script to a GameObject in your scene.
public class RuntimeBlurChildSprites : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("The exact name of the parent GameObject whose children's sprites will be blurred at runtime.")]
    public string parentObjectName = "ParentObjectToBlur";

    [Header("Blur Settings")]
    [Range(1, 50)]
    [Tooltip("The radius of the blur effect. Higher values mean more blur but are MUCH slower at runtime.")]
    public int blurRadius = 3; // Keep this relatively low for runtime performance

    [Header("Runtime Options")]
    [Tooltip("If checked, the blur effect will be applied automatically when the script starts.")]
    public bool blurOnStart = true;

    // --- Private Variables ---
    private const string LogPrefix = "[Runtime Blur] ";
    // Keep track of generated assets to clean them up later if necessary
    private List<Texture2D> generatedTextures = new List<Texture2D>();
    private List<Sprite> generatedSprites = new List<Sprite>();

    void Start()
    {
        if (blurOnStart)
        {
            ApplyBlur();
        }
    }

    /// <summary>
    /// Call this method to initiate the blurring process for the specified parent's children.
    /// Can be called from other scripts or linked to UI events.
    /// </summary>
    public void ApplyBlur()
    {
        Debug.Log(LogPrefix + "Starting runtime blur process...");

        // --- Find the Parent GameObject ---
        GameObject parentObject = GameObject.Find(parentObjectName);
        if (parentObject == null)
        {
            Debug.LogError(LogPrefix + $"Parent GameObject named '{parentObjectName}' not found in the scene. Aborting.");
            return;
        }
        Debug.Log(LogPrefix + $"Found parent object: {parentObject.name}");

        // --- Get All SpriteRenderers in Children ---
        SpriteRenderer[] childRenderers = parentObject.GetComponentsInChildren<SpriteRenderer>(true);

        if (childRenderers.Length == 0)
        {
            Debug.LogWarning(LogPrefix + $"No SpriteRenderers found in the children of '{parentObjectName}'. Nothing to process.");
            return;
        }

        Debug.Log(LogPrefix + $"Found {childRenderers.Length} SpriteRenderers to process. WARNING: This might be slow!");

        // --- Clean up previous generated assets (if any) ---
        // This prevents memory leaks if ApplyBlur is called multiple times.
        CleanupGeneratedAssets();

        int processedCount = 0;
        int skippedCount = 0;

        // --- Process Each SpriteRenderer ---
        foreach (SpriteRenderer renderer in childRenderers)
        {
            if (renderer.sprite == null)
            {
                Debug.LogWarning(LogPrefix + $"Skipping GameObject '{renderer.gameObject.name}' because its SpriteRenderer has no sprite assigned.", renderer.gameObject);
                skippedCount++;
                continue;
            }

            Sprite originalSprite = renderer.sprite;
            Texture2D sourceTexture = originalSprite.texture;

            // --- CRITICAL RUNTIME CHECK: Texture Readability ---
            // We CANNOT change this at runtime. It must be set in the Editor's import settings.
            try
            {
                // Attempt to access pixel data. This will throw an error if not readable.
                sourceTexture.GetPixel(0, 0);
            }
            catch (UnityException e)
            {
                Debug.LogError(LogPrefix + $"Texture '{sourceTexture.name}' for sprite on '{renderer.gameObject.name}' is not readable. " +
                               $"You MUST enable 'Read/Write Enabled' in its import settings in the Unity Editor. Skipping. Error: {e.Message}", renderer.gameObject);
                skippedCount++;
                continue; // Skip this sprite
            }

            // --- Create Blurred Texture (In Memory) ---
            Debug.Log(LogPrefix + $"Processing sprite '{originalSprite.name}' on GameObject '{renderer.gameObject.name}'...");
            // Use the same padded blur function as before
            Texture2D blurredTexture = CreateBlurredTextureWithPadding(sourceTexture, blurRadius);

            if (blurredTexture == null)
            {
                Debug.LogError(LogPrefix + $"Failed to create blurred texture for '{originalSprite.name}'. Skipping.", renderer.gameObject);
                skippedCount++;
                continue;
            }

            // Keep track of the generated texture for later cleanup
            generatedTextures.Add(blurredTexture);

            // --- Create Runtime Sprite ---
            // Define the rectangle covering the entire new texture
            Rect spriteRect = new Rect(0, 0, blurredTexture.width, blurredTexture.height);
            // Use the original sprite's pivot, scaled relative to the new texture size
            Vector2 pivot = originalSprite.pivot / originalSprite.rect.size; // Normalized pivot
                                                                             // Use the original sprite's pixels per unit
            float pixelsPerUnit = originalSprite.pixelsPerUnit;

            Sprite blurredSprite = Sprite.Create(blurredTexture, spriteRect, pivot, pixelsPerUnit);

            if (blurredSprite == null)
            {
                Debug.LogError(LogPrefix + $"Failed to create runtime Sprite for '{originalSprite.name}'. Skipping assignment.", renderer.gameObject);
                // We still created the texture, it's already added to the list for cleanup
                skippedCount++;
                continue;
            }

            // Keep track of the generated sprite for later cleanup
            generatedSprites.Add(blurredSprite);

            // --- Assign the Blurred Sprite ---
            renderer.sprite = blurredSprite; // Assign the new runtime sprite

            Debug.Log(LogPrefix + $"Successfully assigned runtime blurred sprite to '{renderer.gameObject.name}'.");
            processedCount++;
        } // End foreach loop

        Debug.Log(LogPrefix + $"Runtime blur process finished. Processed: {processedCount}, Skipped: {skippedCount}.");
    }


    /// <summary>
    /// Creates a blurred version of the source texture using a Box Blur algorithm,
    /// adding padding around the edges to prevent cutoff. Runs at runtime.
    /// </summary>
    /// <param name="sourceTexture">The original Texture2D (must be readable).</param>
    /// <param name="radius">The blur radius (pixels).</param>
    /// <returns>A new Texture2D (in memory) with the blurred content and padding, or null on error.</returns>
    private Texture2D CreateBlurredTextureWithPadding(Texture2D sourceTexture, int radius)
    {
        // Input validation remains the same
        if (sourceTexture == null || radius <= 0)
        {
            Debug.LogError(LogPrefix + "Blur function received invalid input.");
            return null;
        }

        int originalWidth = sourceTexture.width;
        int originalHeight = sourceTexture.height;
        int newWidth = originalWidth + radius * 2;
        int newHeight = originalHeight + radius * 2;

        // Create the result texture in memory (ARGB32 supports transparency)
        Texture2D resultTexture = new Texture2D(newWidth, newHeight, TextureFormat.ARGB32, false);
        // Optional: Fill with transparent pixels initially
        // Color32[] initialPixels = new Color32[newWidth * newHeight]; // Removed for brevity, default is often black/transparent
        // for(int i=0; i<initialPixels.Length; ++i) initialPixels[i] = new Color32(0,0,0,0);
        // resultTexture.SetPixels32(initialPixels);


        try
        {
            // Get pixel data from the source texture (Requires Read/Write Enabled)
            Color32[] sourcePixels = sourceTexture.GetPixels32();
            Color32[] resultPixels = new Color32[newWidth * newHeight]; // Create array for results

            // --- Box Blur Algorithm with Padding (Identical logic to editor version) ---
            for (int y = 0; y < newHeight; y++)
            {
                for (int x = 0; x < newWidth; x++)
                {
                    float totalR = 0, totalG = 0, totalB = 0, totalA = 0;
                    int pixelCount = 0;

                    for (int ky = -radius; ky <= radius; ky++)
                    {
                        for (int kx = -radius; kx <= radius; kx++)
                        {
                            int sourceSampleX = (x - radius) + kx;
                            int sourceSampleY = (y - radius) + ky;
                            int clampedSourceX = Mathf.Clamp(sourceSampleX, 0, originalWidth - 1);
                            int clampedSourceY = Mathf.Clamp(sourceSampleY, 0, originalHeight - 1);
                            int sourceIndex = clampedSourceY * originalWidth + clampedSourceX;

                            Color32 pixel = sourcePixels[sourceIndex];
                            totalR += pixel.r;
                            totalG += pixel.g;
                            totalB += pixel.b;
                            totalA += pixel.a;
                            pixelCount++;
                        }
                    }

                    int resultIndex = y * newWidth + x;
                    resultPixels[resultIndex] = new Color32(
                        (byte)(totalR / pixelCount),
                        (byte)(totalG / pixelCount),
                        (byte)(totalB / pixelCount),
                        (byte)(totalA / pixelCount)
                    );
                }
            }
            // --- End Box Blur Algorithm ---

            // Apply the blurred pixel data to the result texture
            resultTexture.SetPixels32(resultPixels);
            resultTexture.Apply(false); // Apply changes. 'false' makes it not update mipmaps and potentially faster.

            return resultTexture;
        }
        catch (UnityException ex)
        {
            Debug.LogError(LogPrefix + $"Error during blur processing for texture '{sourceTexture.name}'. Is it Read/Write Enabled? Error: {ex.Message}");
            // Destroy the partially created texture if an error occurs during processing
            if (resultTexture != null) Object.Destroy(resultTexture);
            return null;
        }
        catch (System.Exception e)
        {
            Debug.LogError(LogPrefix + $"An unexpected error occurred during blur processing for texture '{sourceTexture.name}'. Error: {e.Message}");
            if (resultTexture != null) Object.Destroy(resultTexture);
            return null;
        }
    }

    /// <summary>
    /// Cleans up previously generated textures and sprites to prevent memory leaks.
    /// </summary>
    private void CleanupGeneratedAssets()
    {
        Debug.Log(LogPrefix + $"Cleaning up {generatedSprites.Count} previous sprites and {generatedTextures.Count} textures.");
        // Destroy sprites first (they might reference textures)
        foreach (Sprite sprite in generatedSprites)
        {
            if (sprite != null)
            {
                Object.Destroy(sprite);
            }
        }
        generatedSprites.Clear();

        // Then destroy the textures
        foreach (Texture2D texture in generatedTextures)
        {
            if (texture != null)
            {
                Object.Destroy(texture);
            }
        }
        generatedTextures.Clear();
    }

    // --- Cleanup on Destroy ---
    // Ensure generated assets are destroyed when the GameObject holding this script is destroyed.
    void OnDestroy()
    {
        Debug.Log(LogPrefix + "OnDestroy called. Cleaning up generated assets.");
        CleanupGeneratedAssets();
    }
}
