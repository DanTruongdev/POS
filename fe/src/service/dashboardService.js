import { get, post, put, patch, del } from './api';

const dashboardService = {
    getAll: (params) => get('/dashboard', { params }),
    getById: (id) => get(`/dashboard/${id}`),
    create: (data) => post('/dashboard', data),
    update: (id, data) => put(`/dashboard/${id}`, data),
    patch: (id, data) => patch(`/dashboard/${id}`, data),
    delete: (id) => del(`/dashboard/${id}`)
};

export default dashboardService;
