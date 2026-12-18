import api from './axios'

export const gymsApi = {
  getAll: async () => {
    const res = await api.get('/gyms')
    res.data = res.data ? res.data.filter(g => g.activo) : []
    return res
  },
  getAllAdmin: () => api.get('/gyms'),
  create: (payload) => api.post('/gyms', payload),
  update: (id, payload) => api.put(`/gyms/${id}`, payload),
  toggleStatus: (id) => api.patch(`/gyms/${id}/toggle-status`),
  uploadLogo: (id, file) => {
    const formData = new FormData()
    formData.append('file', file)
    return api.post(`/gyms/${id}/logo`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
  },
  removeLogo: (id) => api.delete(`/gyms/${id}/logo`)
}
