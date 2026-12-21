using System;
using System.Collections.Generic;
using UnityEngine;
using WildForge.Items;

namespace WildForge.Crafting
{
    [Serializable]
    public sealed class CraftingJob
    {
        public string recipeId;
        public string outputItemId;
        public int outputRemaining;
        public float remainingSeconds;
    }

    [Serializable]
    public sealed class CraftingSnapshot
    {
        public List<CraftingJob> queue = new List<CraftingJob>();
        public List<string> discoveredRecipes = new List<string>();
    }

    public sealed class PlayerCrafting : MonoBehaviour
    {
        public PlayerInventory inventory;
        public List<CraftingJob> queue = new List<CraftingJob>();
        public HashSet<string> discoveredRecipes = new HashSet<string>();
        public string StatusMessage { get; private set; }

        private void Awake()
        {
            if(inventory==null)inventory=GetComponent<PlayerInventory>();
        }

        private void Update()
        {
            if(queue==null||queue.Count==0)return;
            var job=queue[0];
            if(job.remainingSeconds>0f)
            {
                job.remainingSeconds=Mathf.Max(0f,job.remainingSeconds-Time.deltaTime);
                return;
            }
            var accepted=inventory!=null?inventory.Add(job.outputItemId,job.outputRemaining):0;
            job.outputRemaining-=accepted;
            if(job.outputRemaining<=0)
            {
                StatusMessage="Üretildi: "+LegacyItemCatalog.GetDisplayName(job.outputItemId);
                queue.RemoveAt(0);
            }
            else StatusMessage="Envanter dolu: "+LegacyItemCatalog.GetDisplayName(job.outputItemId);
        }

        public bool Enqueue(string recipeId)
        {
            if(inventory==null){StatusMessage="Envanter bulunamadı.";return false;}
            if(queue.Count>=LegacyRecipeCatalog.MaximumQueue){StatusMessage="Üretim kuyruğu dolu.";return false;}
            if(!LegacyRecipeCatalog.TryGet(recipeId,out var recipe)){StatusMessage="Tarif bulunamadı.";return false;}
            if(recipe.Hidden&&!discoveredRecipes.Contains(recipeId)){StatusMessage="Bu tarif henüz keşfedilmedi.";return false;}
            if(!HasRequiredStation(recipe.RequiredStation)){StatusMessage="Gerekli üretim istasyonu yakında değil.";return false;}
            foreach(var requirement in recipe.Requirements)
                if(!inventory.Has(requirement.ItemId,requirement.Quantity))
                {
                    StatusMessage="Eksik malzeme: "+LegacyItemCatalog.GetDisplayName(requirement.ItemId);
                    return false;
                }
            foreach(var requirement in recipe.Requirements)
                inventory.Remove(requirement.ItemId,requirement.Quantity);
            queue.Add(new CraftingJob
            {
                recipeId=recipe.Id,
                outputItemId=recipe.OutputItemId,
                outputRemaining=recipe.OutputQuantity,
                remainingSeconds=recipe.CraftSeconds
            });
            StatusMessage="Üretim kuyruğa eklendi: "+LegacyItemCatalog.GetDisplayName(recipe.OutputItemId);
            return true;
        }

        public void DiscoverRecipe(string recipeId)
        {
            if(LegacyRecipeCatalog.Get(recipeId)!=null)discoveredRecipes.Add(recipeId);
        }

        private bool HasRequiredStation(string stationId)
        {
            if(string.IsNullOrEmpty(stationId))return true;
            var stations=FindObjectsOfType<LegacyCraftingStation>();
            foreach(var station in stations)
            {
                if(station==null||station.stationId!=stationId)continue;
                var range=Mathf.Max(2.5f,station.interactionRange);
                if(Vector3.Distance(transform.position,station.transform.position)<=range)return true;
            }
            return false;
        }

        public CraftingSnapshot Capture()
        {
            var snapshot=new CraftingSnapshot{queue=CaptureQueue()};
            foreach(var recipe in discoveredRecipes)snapshot.discoveredRecipes.Add(recipe);
            return snapshot;
        }

        public void Restore(CraftingSnapshot snapshot)
        {
            RestoreQueue(snapshot!=null?snapshot.queue:null);
            discoveredRecipes=new HashSet<string>();
            if(snapshot!=null&&snapshot.discoveredRecipes!=null)
                foreach(var recipe in snapshot.discoveredRecipes)
                    if(LegacyRecipeCatalog.Get(recipe)!=null)discoveredRecipes.Add(recipe);
        }

        public List<CraftingJob> CaptureQueue()
        {
            var copy=new List<CraftingJob>();
            foreach(var job in queue)
                if(job!=null)copy.Add(new CraftingJob{recipeId=job.recipeId,outputItemId=job.outputItemId,
                    outputRemaining=job.outputRemaining,remainingSeconds=job.remainingSeconds});
            return copy;
        }

        public void RestoreQueue(List<CraftingJob> snapshot)
        {
            queue=new List<CraftingJob>();
            if(snapshot==null)return;
            foreach(var job in snapshot)
                if(job!=null&&job.outputRemaining>0)queue.Add(new CraftingJob{recipeId=job.recipeId,
                    outputItemId=job.outputItemId,outputRemaining=job.outputRemaining,
                    remainingSeconds=Mathf.Max(0f,job.remainingSeconds)});
        }
    }
}
