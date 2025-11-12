
using FUNewsManagementSystem.Common.Requests;
using FUNewsManagementSystem.Repository.Models;
using FUNewsManagementSystem.Repository.Repositories;

namespace FUNewsManagementSystem.Service.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<bool> Create(TagRequest request)
        {
            try
            {
                var tagExist = await _tagRepository.GetByName(request.TagName);
                if (tagExist != null) throw new Exception($"Tag Name already exist with name {request.TagName}");
                tagExist = new Tag
                {
                    TagName = request.TagName,
                    Note = request.Note,
                };
                var result = await _tagRepository.Create(tagExist);
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var tagExist = await _tagRepository.GetById(id);
                if (tagExist == null) throw new Exception("Tag do not exist");
                var result = await _tagRepository.Delete(tagExist);
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<List<Tag>> GetAll()
        {
            try
            {
                var result = await _tagRepository.GetTags();
                return result ?? null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<Tag> GetById(int id)
        {
            try
            {
                var tagExist = await _tagRepository.GetById(id);
                if (tagExist == null) throw new Exception("Tag do not exist");
                return tagExist ?? null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<bool> Update(int id, TagRequest request)
        {
            try
            {
                var tagExist = await _tagRepository.GetById(id);
                if (tagExist == null) throw new Exception("Tag do not exist");
                if (!string.IsNullOrEmpty(request.TagName)) tagExist.TagName = request.TagName;
                if (!string.IsNullOrEmpty(request.Note)) tagExist.Note = request.Note;
                var result = await _tagRepository.Update(tagExist);
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
    }
}
