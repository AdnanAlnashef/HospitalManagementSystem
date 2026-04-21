using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.IRepository;

namespace HospitalManagementSystem.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            IncludeFields = true
        };

        public GenericRepository(string filePath)
        {
            _filePath = filePath;
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        public void Add(T entity)
        {
            var items = GetAll();
            entity.Id = NewId();
            items.Add(entity);
            Save(items);
        }

        public void Delete(int id)
        {
            var items = GetAll();
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                items.Remove(item);
                Save(items);
            }
        }

        public List<T> GetAll()
        {
            var jsonData = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<T>>(jsonData, _options) ?? new List<T>();
        }

        public T GetById(int id)
        {
            return GetAll()
                .FirstOrDefault(e => e.Id == id);
        }

        public void Update(T entity)
        {
            var items = GetAll();
            var index = items.FindIndex(x => x.Id == entity.Id);

            if (index == -1)
                throw new Exception("Item not found");

            items[index] = entity;
            Save(items);
        }

        protected void Save(List<T> items)
        {
            var json = JsonSerializer.Serialize(items, _options);
            File.WriteAllText(_filePath, json);
        }

        private int NewId()
        {
            var items = GetAll();
            return items.Count == 0
                    ? 1
                    : items.Max(x => x.Id) + 1;
        }
    }
}
