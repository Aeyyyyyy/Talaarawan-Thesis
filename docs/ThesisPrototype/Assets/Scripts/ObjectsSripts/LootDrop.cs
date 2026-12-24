using UnityEngine;

public class LootDrop : MonoBehaviour
{
    private Item itemData;
    private int amount;
    public SpriteRenderer spriteRenderer;
    public Rigidbody rb;

    private Transform player;
    private bool isFollowing = false;
    public float delay = 0.5f;
    public float followSpeed = 5f;
    public float timer = 0f;
    public float magnetDistance = 5f;
    public Collider lootCollider;

    public void setupLoot(Item data, int qty)
    {
        itemData = data;
        amount = qty;
        spriteRenderer.sprite = itemData.getItemIcon;

        Vector3 randomDirection = new Vector3(Random.Range(-1f, 1f), 1f, Random.Range(-1f, 1f)).normalized;
        rb.AddForce(randomDirection * 5f, ForceMode.Impulse);
    }
    private void Update()
    {
        if(player == null) player = GameObject.FindGameObjectWithTag("Player").transform;

        timer += Time.deltaTime;

        float distance = Vector3.Distance(transform.position, player.position);
        if (timer > delay && distance < magnetDistance)
        {
            isFollowing = true;
            lootCollider.isTrigger = true;
        }

        if(isFollowing)
        {
            rb.isKinematic = true;
            
            transform.position = Vector3.Lerp(transform.position, player.position, followSpeed * Time.deltaTime);

            if (distance < 0.3f)
            {
                if (InventoryManager.Instance.AddItem(itemData.getItemID, amount))
                {
                    GameEvents.TriggerQuestAction(GoalType.Harvest, itemData.getItemID, amount);
                    Destroy(gameObject);
                }
                else
                {
                    isFollowing = false;
                    rb.isKinematic = false;
                    lootCollider.isTrigger = false;
                    timer = 0;
                    rb.AddForce(Vector3.up * 3f, ForceMode.Impulse);
                }
            }
        }
    }
}