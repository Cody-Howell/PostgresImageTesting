import './App.css'
import { useState, useEffect } from 'react'

function App() {
  const [selectedFile, setSelectedFile] = useState<File | null>(null)
  const [uploading, setUploading] = useState(false)
  const [uploadResult, setUploadResult] = useState<string>('')
  const [imageId, setImageId] = useState<string>('')
  const [imageSource, setImageSource] = useState<'postgres' | 'local'>('postgres')
  const [availableIds, setAvailableIds] = useState<number[]>([])
  const [loadingIds, setLoadingIds] = useState(false)

  const loadImageIds = async () => {
    setLoadingIds(true)
    try {
      const response = await fetch('/api/ids')
      const ids = await response.json()
      setAvailableIds(ids)
    } catch (error) {
      console.error('Failed to load image IDs:', error)
    } finally {
      setLoadingIds(false)
    }
  }

  // Load IDs on component mount
  useEffect(() => {
    loadImageIds()
  }, [])

  const handleFileChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0] || null
    setSelectedFile(file)
    setUploadResult('')
  }

  const handleUpload = async () => {
    if (!selectedFile) {
      setUploadResult('Please select a file')
      return
    }

    setUploading(true)
    setUploadResult('')

    try {
      const formData = new FormData()
      formData.append('file', selectedFile)

      const response = await fetch('/api/upload', {
        method: 'POST',
        body: formData
      })

      const result = await response.json()
      
      if (response.ok) {
        setUploadResult(`Upload successful! Image ID: ${result.id}`)
        setSelectedFile(null)
        // Reset file input
        const fileInput = document.getElementById('fileInput') as HTMLInputElement
        if (fileInput) fileInput.value = ''
        // Reload IDs after successful upload
        await loadImageIds()
        // Set the newly uploaded image as selected
        setImageId(result.id.toString())
      } else {
        setUploadResult(`Upload failed: ${result.title || result.message || 'Unknown error'}`)
      }
    } catch (error) {
      setUploadResult(`Upload failed: ${error}`)
    } finally {
      setUploading(false)
    }
  }

  const getImageUrl = (id: string) => {
    return `/api/images/${imageSource}/${id}`
  }

  return (
    <>
      <div>
        <h2>API Health Check</h2>
        <button onClick={async () => {
          fetch("/api").then(a => a.text()).then(a => console.log(a))
        }}>Hit default endpoint</button>
        <button onClick={loadImageIds} disabled={loadingIds}>
          {loadingIds ? 'Loading...' : 'Refresh IDs'}
        </button>
        
        <h2>Image Upload</h2>
        <div>
          <input 
            id="fileInput"
            type="file" 
            accept="image/*" 
            onChange={handleFileChange}
            disabled={uploading}
          />
          <button 
            onClick={handleUpload} 
            disabled={!selectedFile || uploading}
          >
            {uploading ? 'Uploading...' : 'Upload Image'}
          </button>
        </div>
        
        {uploadResult && (
          <p style={{ color: uploadResult.includes('successful') ? 'green' : 'red' }}>
            {uploadResult}
          </p>
        )}

        <h2>View Single Image</h2>
        <div>
          <label>
            Image ID: 
            <select 
              value={imageId} 
              onChange={(e) => setImageId(e.target.value)}
              style={{ marginLeft: '10px', marginRight: '20px' }}
            >
              <option value="">Select an image ID</option>
              {availableIds.map((id) => (
                <option key={id} value={id.toString()}>
                  {id}
                </option>
              ))}
            </select>
          </label>
          
          <label>
            Source: 
            <select 
              value={imageSource} 
              onChange={(e) => setImageSource(e.target.value as 'postgres' | 'local')}
              style={{ marginLeft: '10px' }}
            >
              <option value="postgres">Postgres (Database)</option>
              <option value="local">Local (File System)</option>
            </select>
          </label>
        </div>

        {availableIds.length === 0 && !loadingIds && (
          <p style={{ color: 'gray', fontStyle: 'italic' }}>
            No images found. Upload an image to get started.
          </p>
        )}

        {imageId && (
          <div style={{ marginTop: '20px' }}>
            <h3>Image Preview ({imageSource})</h3>
            <img 
              src={getImageUrl(imageId)} 
              alt={`Image ${imageId}`}
              style={{ 
                maxWidth: '500px', 
                maxHeight: '500px', 
                border: '1px solid #ccc',
                display: 'block'
              }}
              onError={(e) => {
                (e.target as HTMLImageElement).style.display = 'none'
                console.error('Failed to load image')
              }}
              onLoad={(e) => {
                (e.target as HTMLImageElement).style.display = 'block'
              }}
            />
            <p>Image URL: <code>{getImageUrl(imageId)}</code></p>
          </div>
        )}
      </div>
    </>
  )
}

export default App
