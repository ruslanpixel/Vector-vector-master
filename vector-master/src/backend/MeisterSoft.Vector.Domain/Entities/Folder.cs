using MeisterSoft.Vector.Domain.Entities.Base;
using MeisterSoft.Vector.Domain.Exceptions;
using MeisterSoft.Vector.Domain.Marks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class Folder : Entity
    {
        public string Name { get; private set; }

        public Guid? ParentId { get; private set; }
        public Folder Parent { get; private set; }

        public ICollection<Folder> Children { get; private set; }

        public ICollection<Mark> Marks { get; private set; }

        /// <summary>
        /// For ef core
        /// </summary>
        private Folder()
        {

        }

        /// <summary>
        /// Create folder as root. Called only from Factory.
        /// </summary>
        /// <param name="name"></param>
        public Folder(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Create folder as child
        /// </summary>
        internal Folder(Folder parentFolder, string name) : this(name)
        {
            Parent = parentFolder;
            ParentId = parentFolder.Id;
        }

        internal void Delete()
        {
            if (HasMarks() || HasSubFolders())
                throw new BadRequestException("Cannot delete non-empty Folder");

            IsDeleted = true;
        }

        public void AddMark(Mark mark)
        {
            DomainAsserts.NotNull(mark);

            if (HasSubFolders())
                throw new BadRequestException("This folder has subfolders");

            if (HasMarkWithTitle(mark.Title))
                throw new BadRequestException("Folder already contains Mark with some title");

            Marks.Add(mark);
        }

        internal void Update(string name)
        {
            Name = name;
        }

        internal Folder AddSubFolder(string folderName)
        {
            DomainAsserts.Included(Children);

            if (HasMarks())
                throw new BadRequestException("Parent folder has marks");

            if (HasFolderWithName(folderName))
                throw new BadRequestException("Dublicate folder name");

            Folder folder = new Folder(this, folderName);
            Children.Add(folder);

            return folder;
        }

        private bool HasMarkWithTitle(string title)
        {
            DomainAsserts.NotNull(title);
            DomainAsserts.Included(Marks);

            return Marks
                .Where(mark => !mark.IsDeleted)
                .Any(mark => mark.Title == title);
        }

        private bool HasFolderWithName(string folderName)
        {
            DomainAsserts.Included(Children);

            return Children
                .Where(folder => !folder.IsDeleted)
                .Any(folder => folder.Name == folderName);
        }

        private bool HasSubFolders()
        {
            DomainAsserts.Included(Children);

            return Children
                .Where(folder => !folder.IsDeleted)
                .Any();
        }

        private bool HasMarks()
        {
            DomainAsserts.Included(Marks);

            return Marks
                .Where(folder => !folder.IsDeleted)
                .Any();
        }
    }
}
